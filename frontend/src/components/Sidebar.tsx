'use client';
import { useState, useEffect, useRef } from 'react';
import Link from 'next/link';
import { usePathname } from 'next/navigation';
import { useAuth } from '@/contexts/AuthContext';
import { useNotification } from '@/contexts/NotificationContext';
import GlobalSearch from './GlobalSearch';

const navGroups = [
  {
    label: 'Tổng quan',
    items: [
      { icon: '📊', label: 'Dashboard', href: '/dashboard' },
    ]
  },
  {
    label: 'Bán hàng',
    items: [
      { icon: '🏘️', label: 'Giỏ hàng', href: '/gio-hang' },
      { icon: '👥', label: 'Khách hàng', href: '/khach-hang' },
      { icon: '📅', label: 'Công việc', href: '/tasks' },
      { icon: '📝', label: 'Giao dịch', href: '/giao-dich' },
      { icon: '💰', label: 'Hoa hồng & KPI', href: '/hoa-hong' },
    ]
  },
  {
    label: 'Marketing',
    items: [
      { icon: '📢', label: 'Chiến dịch', href: '/chien-dich' },
      { icon: '🎯', label: 'Leads', href: '/leads' },
    ]
  },
  {
    label: 'Quản lý',
    items: [
      { icon: '🏗️', label: 'Dự án', href: '/du-an' },
      { icon: '✅', label: 'Phê duyệt', href: '/phe-duyet' },
      { icon: '📈', label: 'Báo cáo', href: '/bao-cao' },
    ]
  },
  {
    label: 'Hệ thống',
    items: [
      { icon: '👥', label: 'Nhân viên', href: '/quan-ly-users' },
      { icon: '⚙️', label: 'Cài đặt', href: '/cai-dat' },
    ]
  },
];

function getInitials(name: string) {
  return name.split(' ').slice(-2).map(w => w[0]).join('').toUpperCase();
}

export default function Sidebar() {
  const pathname = usePathname();
  const [isOpen, setIsOpen] = useState(false);
  const { user, logout } = useAuth();
  const { unreadCount, clearUnread, notifications } = useNotification();
  const [showNotifs, setShowNotifs] = useState(false);
  const notifRef = useRef<HTMLDivElement>(null);

  useEffect(() => { setIsOpen(false); setShowNotifs(false); }, [pathname]);

  useEffect(() => {
    const handleClickOutside = (event: MouseEvent) => {
      if (notifRef.current && !notifRef.current.contains(event.target as Node)) {
        setShowNotifs(false);
      }
    };
    document.addEventListener('mousedown', handleClickOutside);
    return () => document.removeEventListener('mousedown', handleClickOutside);
  }, []);

  return (
    <>
      <button
        className="sidebar-toggle-btn"
        onClick={() => setIsOpen(!isOpen)}
        aria-label="Menu"
      >
        ☰
      </button>

      {/* Backdrop cho mobile */}
      {isOpen && (
        <div 
          className="sidebar-backdrop" 
          onClick={() => setIsOpen(false)}
        />
      )}

      <aside className={`sidebar ${isOpen ? 'open' : ''}`}>
        <div className="sidebar-logo">
          <div className="logo-mark">
            <div className="logo-icon">PN</div>
            <div>
              <div className="logo-text">Phương Nam</div>
              <div className="logo-sub">BĐS & Xây dựng</div>
            </div>
          </div>
        </div>

        <GlobalSearch />

        <nav style={{ flex: 1, padding: '0 0 8px 0', overflowY: 'auto' }}>
          {navGroups
            .map(group => {
              let items = group.items;
              if (user?.role === 'Sales') {
                items = items.filter(item => 
                  !['/phe-duyet', '/bao-cao', '/quan-ly-users'].includes(item.href)
                );
              }
              return { ...group, items };
            })
            .filter(group => group.items.length > 0)
            .map(group => (
            <div key={group.label} className="nav-section">
              <div className="nav-label">{group.label}</div>
              {group.items.map(item => (
                <Link
                  key={item.href}
                  href={item.href}
                  className={`nav-item ${pathname.startsWith(item.href) ? 'active' : ''}`}
                >
                  <span className="nav-icon">{item.icon}</span>
                  <span>{item.label}</span>
                </Link>
              ))}
            </div>
          ))}
        </nav>

        {/* User footer */}
        <div style={{ padding: '12px 16px', borderTop: '1px solid var(--border)' }}>
          <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', marginBottom: 12 }}>
            <span style={{ fontSize: 12, fontWeight: 600, color: 'var(--text-muted)' }}>TÀI KHOẢN</span>
            <div ref={notifRef} style={{ position: 'relative' }}>
              <div 
                style={{ cursor: 'pointer', padding: '0 4px' }} 
                onClick={() => { clearUnread(); setShowNotifs(!showNotifs); }} 
                title="Thông báo"
              >
                <span style={{ fontSize: 18 }}>🔔</span>
              {unreadCount > 0 && (
                <span style={{
                  position: 'absolute', top: -4, right: -4,
                  background: 'var(--danger, #ef4444)', color: 'white',
                  fontSize: 10, fontWeight: 700, padding: '0 4px',
                  borderRadius: 10, minWidth: 16, textAlign: 'center'
                }}>
                  {unreadCount > 99 ? '99+' : unreadCount}
                </span>
              )}
              </div>

              {/* Notification Dropdown */}
              {showNotifs && (
                <div style={{
                  position: 'absolute', bottom: '100%', right: -10, 
                  marginBottom: 12, width: 240, 
                  background: 'var(--bg-card)', border: '1px solid var(--border)',
                  borderRadius: 12, boxShadow: '0 -4px 24px rgba(0,0,0,0.4)',
                  zIndex: 200, overflow: 'hidden', display: 'flex', flexDirection: 'column'
                }}>
                  <div style={{ padding: '12px 16px', background: 'var(--surface)', borderBottom: '1px solid var(--border)', fontWeight: 600, fontSize: 13 }}>
                    Thông báo mới nhất
                  </div>
                  <div style={{ maxHeight: '40vh', overflowY: 'auto' }}>
                    {notifications.length === 0 ? (
                      <div style={{ padding: 24, textAlign: 'center', color: 'var(--text-muted)', fontSize: 12 }}>
                        Không có thông báo nào.
                      </div>
                    ) : (
                      notifications.slice(0, 20).map((n, i) => (
                        <div key={i} style={{ 
                          padding: '12px 16px', borderBottom: '1px solid var(--border)',
                          background: i < unreadCount ? 'rgba(37,99,168,0.1)' : 'transparent',
                          transition: 'background 0.2s'
                        }}>
                          <div style={{ display: 'flex', alignItems: 'center', gap: 6, marginBottom: 4 }}>
                            <span style={{ fontSize: 14 }}>
                              {n.type === 'success' ? '✅' : n.type === 'error' ? '❌' : n.type === 'warning' ? '⚠️' : 'ℹ️'}
                            </span>
                            <span style={{ fontWeight: 600, fontSize: 12, color: 'var(--text-primary)' }}>{n.title}</span>
                          </div>
                          <div style={{ fontSize: 11, color: 'var(--text-secondary)', lineHeight: 1.4 }}>
                            {n.message}
                          </div>
                          <div style={{ fontSize: 10, color: 'var(--text-muted)', marginTop: 6, textAlign: 'right' }}>
                            {new Date(n.timestamp).toLocaleString('vi-VN')}
                          </div>
                        </div>
                      ))
                    )}
                  </div>
                </div>
              )}
            </div>
          </div>
          <div style={{ display: 'flex', alignItems: 'center', gap: 10, marginBottom: 8 }}>
            <div style={{
              width: 36, height: 36, borderRadius: '50%',
              background: 'var(--grad-primary)',
              display: 'flex', alignItems: 'center', justifyContent: 'center',
              fontSize: 13, fontWeight: 700, flexShrink: 0
            }}>
              {user ? getInitials(user.fullName) : 'AD'}
            </div>
            <div style={{ minWidth: 0, flex: 1 }}>
              <div style={{ fontSize: 13, fontWeight: 600, whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis' }}>
                {user?.fullName ?? 'Người dùng'}
              </div>
              <div style={{ fontSize: 11, color: 'var(--accent)' }}>
                {user?.role ?? '—'}
              </div>
            </div>
          </div>
          <button
            id="btn-logout"
            onClick={() => logout()}
            style={{
              width: '100%', display: 'flex', alignItems: 'center', gap: 8,
              padding: '7px 10px', borderRadius: 8,
              background: 'transparent', border: '1px solid var(--border)',
              color: 'var(--text-secondary)', fontSize: 12, cursor: 'pointer',
              transition: 'all 0.15s', fontFamily: 'inherit'
            }}
            onMouseEnter={e => {
              (e.currentTarget as HTMLButtonElement).style.background = 'hsl(0 84% 60% / 0.1)';
              (e.currentTarget as HTMLButtonElement).style.borderColor = 'hsl(0 84% 60% / 0.4)';
              (e.currentTarget as HTMLButtonElement).style.color = 'hsl(0 84% 60%)';
            }}
            onMouseLeave={e => {
              (e.currentTarget as HTMLButtonElement).style.background = 'transparent';
              (e.currentTarget as HTMLButtonElement).style.borderColor = 'var(--border)';
              (e.currentTarget as HTMLButtonElement).style.color = 'var(--text-secondary)';
            }}
          >
            <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2">
              <path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4"/><polyline points="16 17 21 12 16 7"/><line x1="21" y1="12" x2="9" y2="12"/>
            </svg>
            Đăng xuất
          </button>
        </div>
      </aside>
    </>
  );
}
