'use client';

import React, { createContext, useContext, useEffect, useState } from 'react';
import * as signalR from '@microsoft/signalr';
import toast from 'react-hot-toast';

export interface NotificationMessage {
  title: string;
  message: string;
  type: 'success' | 'error' | 'info' | 'warning';
  timestamp: string;
}

interface NotificationContextType {
  notifications: NotificationMessage[];
  unreadCount: number;
  clearUnread: () => void;
}

const NotificationContext = createContext<NotificationContextType>({
  notifications: [],
  unreadCount: 0,
  clearUnread: () => {},
});

export const useNotification = () => useContext(NotificationContext);

export function NotificationProvider({ children }: { children: React.ReactNode }) {
  const [notifications, setNotifications] = useState<NotificationMessage[]>([]);
  const [unreadCount, setUnreadCount] = useState(0);

  // Load from local storage on mount
  useEffect(() => {
    if (typeof window !== 'undefined') {
      const savedNotifs = localStorage.getItem('crm_notifications');
      const savedUnread = localStorage.getItem('crm_unread_count');
      if (savedNotifs) setNotifications(JSON.parse(savedNotifs));
      if (savedUnread) setUnreadCount(parseInt(savedUnread, 10));
    }
  }, []);

  // Save to local storage when state changes
  useEffect(() => {
    if (typeof window !== 'undefined' && (notifications.length > 0 || unreadCount > 0)) {
      localStorage.setItem('crm_notifications', JSON.stringify(notifications));
      localStorage.setItem('crm_unread_count', unreadCount.toString());
    }
  }, [notifications, unreadCount]);

  useEffect(() => {
    // Chỉ connect client-side
    if (typeof window === 'undefined') return;

    const apiUrl = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:8080';
    
    const connection = new signalR.HubConnectionBuilder()
      .withUrl(`${apiUrl}/hubs/notifications`, {
        accessTokenFactory: () => localStorage.getItem('access_token') || ''
      })
      .withAutomaticReconnect()
      .build();

    connection.on('ReceiveNotification', (notification: NotificationMessage) => {
      setNotifications((prev) => [notification, ...prev]);
      setUnreadCount((prev) => prev + 1);

      // Hiển thị toast
      if (notification.type === 'success') {
        toast.success(`${notification.title}\n${notification.message}`, { duration: 5000 });
      } else if (notification.type === 'error') {
        toast.error(`${notification.title}\n${notification.message}`, { duration: 5000 });
      } else {
        toast(`${notification.title}\n${notification.message}`, { duration: 5000 });
      }
    });

    let isMounted = true;

    // Delay start 100ms để né React 18 Strict Mode double-invoke
    // Nếu bị unmount ngay lập tức thì sẽ bị clear timeout, không gọi start() nữa.
    const startTimeout = setTimeout(() => {
      connection.start()
        .then(() => {
          if (isMounted) console.log('✅ SignalR connected');
          else connection.stop();
        })
        .catch((err) => console.error('❌ SignalR connection error: ', err));
    }, 100);

    return () => {
      isMounted = false;
      clearTimeout(startTimeout);
      if (connection.state === signalR.HubConnectionState.Connected) {
        connection.stop();
      }
    };
  }, []);

  const clearUnread = () => {
    setUnreadCount(0);
    localStorage.setItem('crm_unread_count', '0');
  };

  return (
    <NotificationContext.Provider value={{ notifications, unreadCount, clearUnread }}>
      {children}
    </NotificationContext.Provider>
  );
}
