'use client';
import React, { createContext, useContext, useState, useEffect, useCallback } from 'react';
import { authApi, type UserInfo, type LoginRequest } from '@/lib/api';

interface AuthContextValue {
  user: UserInfo | null;
  isLoading: boolean;
  isAuthenticated: boolean;
  login: (creds: LoginRequest) => Promise<{ success: boolean; message?: string }>;
  logout: () => Promise<void>;
}

const AuthContext = createContext<AuthContextValue | null>(null);

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const [user, setUser] = useState<UserInfo | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  // Restore session on mount
  useEffect(() => {
    const token = localStorage.getItem('access_token');
    const cached = localStorage.getItem('user_info');
    if (token && cached) {
      try {
        setUser(JSON.parse(cached));
      } catch {
        localStorage.removeItem('user_info');
      }
    }
    setIsLoading(false);
  }, []);

  const login = useCallback(async (creds: LoginRequest) => {
    try {
      const res = await authApi.login(creds);
      const { data } = res.data;
      if (!res.data.success || !data) {
        return { success: false, message: res.data.message ?? 'Đăng nhập thất bại' };
      }
      localStorage.setItem('access_token', data.accessToken);
      localStorage.setItem('user_info', JSON.stringify(data.user));
      setUser(data.user);
      return { success: true };
    } catch (err: unknown) {
      const axiosErr = err as { response?: { data?: { message?: string } } };
      return {
        success: false,
        message: axiosErr.response?.data?.message ?? 'Không thể kết nối máy chủ',
      };
    }
  }, []);

  const logout = useCallback(async () => {
    try { await authApi.logout(); } catch { /* ignore */ }
    localStorage.removeItem('access_token');
    localStorage.removeItem('user_info');
    setUser(null);
    window.location.href = '/login';
  }, []);

  return (
    <AuthContext.Provider value={{ user, isLoading, isAuthenticated: !!user, login, logout }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error('useAuth must be used within AuthProvider');
  return ctx;
}
