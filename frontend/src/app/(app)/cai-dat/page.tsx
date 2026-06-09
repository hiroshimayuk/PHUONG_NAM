'use client';
import { useEffect, useState } from 'react';
import { accountApi, UserProfile } from '@/lib/api';

type Tab = 'profile' | 'security';

export default function CaiDatPage() {
  const [tab, setTab] = useState<Tab>('profile');
  const [profile, setProfile] = useState<UserProfile | null>(null);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [toast, setToast] = useState<{ msg: string; type: 'success' | 'error' } | null>(null);

  // Profile form state
  const [fullName, setFullName] = useState('');
  const [phone, setPhone] = useState('');
  const [avatarUrl, setAvatarUrl] = useState('');

  // Password form state
  const [currentPwd, setCurrentPwd] = useState('');
  const [newPwd, setNewPwd] = useState('');
  const [confirmPwd, setConfirmPwd] = useState('');
  const [showPwd, setShowPwd] = useState(false);

  const showToast = (msg: string, type: 'success' | 'error') => {
    setToast({ msg, type });
    setTimeout(() => setToast(null), 4000);
  };

  useEffect(() => {
    loadProfile();
  }, []);

  async function loadProfile() {
    try {
      const res = await accountApi.getProfile();
      const p = res.data.data;
      setProfile(p);
      setFullName(p.fullName);
      setPhone(p.phoneNumber ?? '');
      setAvatarUrl(p.avatarUrl ?? '');
    } catch {
      showToast('Không thể tải thông tin tài khoản.', 'error');
    } finally {
      setLoading(false);
    }
  }

  async function handleUpdateProfile(e: React.FormEvent) {
    e.preventDefault();
    if (!fullName.trim()) { showToast('Họ tên không được để trống.', 'error'); return; }
    setSaving(true);
    try {
      await accountApi.updateProfile({ fullName: fullName.trim(), phoneNumber: phone || undefined, avatarUrl: avatarUrl || undefined });
      showToast('Cập nhật thông tin thành công!', 'success');
      // Cập nhật profile local
      setProfile(prev => prev ? { ...prev, fullName: fullName.trim(), phoneNumber: phone || undefined, avatarUrl: avatarUrl || undefined } : prev);
    } catch (err: unknown) {
      const msg = (err as { response?: { data?: { message?: string } } })?.response?.data?.message ?? 'Cập nhật thất bại.';
      showToast(msg, 'error');
    } finally {
      setSaving(false);
    }
  }

  async function handleChangePassword(e: React.FormEvent) {
    e.preventDefault();
    if (!currentPwd || !newPwd || !confirmPwd) { showToast('Vui lòng điền đầy đủ.', 'error'); return; }
    if (newPwd !== confirmPwd) { showToast('Mật khẩu mới và xác nhận không khớp.', 'error'); return; }
    if (newPwd.length < 6) { showToast('Mật khẩu mới phải ít nhất 6 ký tự.', 'error'); return; }
    setSaving(true);
    try {
      await accountApi.changePassword({ currentPassword: currentPwd, newPassword: newPwd, confirmPassword: confirmPwd });
      showToast('Đổi mật khẩu thành công! Vui lòng đăng nhập lại.', 'success');
      setCurrentPwd(''); setNewPwd(''); setConfirmPwd('');
      setTimeout(() => { localStorage.clear(); window.location.href = '/login'; }, 2500);
    } catch (err: unknown) {
      const msg = (err as { response?: { data?: { message?: string } } })?.response?.data?.message ?? 'Đổi mật khẩu thất bại.';
      showToast(msg, 'error');
    } finally {
      setSaving(false);
    }
  }

  const getRoleBadge = (role: string) => {
    const map: Record<string, { label: string; color: string }> = {
      GiamDoc: { label: 'Giám Đốc', color: '#a78bfa' },
      QuanLy:  { label: 'Quản Lý',  color: '#60a5fa' },
      Sales:   { label: 'Sales',    color: '#34d399' },
      Marketing: { label: 'Marketing', color: '#f59e0b' },
    };
    return map[role] ?? { label: role, color: '#94a3b8' };
  };

  const initials = profile?.fullName
    .split(' ').map(w => w[0]).slice(-2).join('').toUpperCase() ?? '??';

  return (
    <div style={{ maxWidth: 800, margin: '0 auto', padding: '2rem 1rem' }}>
      {/* Toast */}
      {toast && (
        <div style={{
          position: 'fixed', top: 24, right: 24, zIndex: 9999,
          background: toast.type === 'success' ? 'var(--color-success, #10b981)' : 'var(--color-danger, #ef4444)',
          color: '#fff', padding: '0.875rem 1.5rem', borderRadius: 12,
          boxShadow: '0 8px 32px rgba(0,0,0,0.25)', fontWeight: 600,
          animation: 'fadeInDown 0.3s ease',
        }}>
          {toast.type === 'success' ? '✅' : '❌'} {toast.msg}
        </div>
      )}

      {/* Header */}
      <div style={{ marginBottom: '2rem' }}>
        <h1 style={{ fontSize: '1.75rem', fontWeight: 700, margin: 0 }}>Cài đặt tài khoản</h1>
        <p style={{ color: 'var(--color-text-muted)', marginTop: 4 }}>Quản lý thông tin cá nhân và bảo mật tài khoản</p>
      </div>

      {loading ? (
        <div style={{ display: 'flex', justifyContent: 'center', padding: '4rem', color: 'var(--color-text-muted)' }}>
          <div className="spinner" />
        </div>
      ) : (
        <div style={{ display: 'grid', gap: '1.5rem' }}>
          {/* Profile Card Header */}
          <div className="card" style={{ padding: '2rem', display: 'flex', alignItems: 'center', gap: '1.5rem', flexWrap: 'wrap' }}>
            {/* Avatar */}
            <div style={{
              width: 80, height: 80, borderRadius: '50%',
              background: 'linear-gradient(135deg, var(--color-primary), var(--color-accent, #a78bfa))',
              display: 'flex', alignItems: 'center', justifyContent: 'center',
              fontSize: '1.75rem', fontWeight: 700, color: '#fff',
              flexShrink: 0, boxShadow: '0 4px 20px rgba(0,0,0,0.2)',
              overflow: 'hidden',
            }}>
              {profile?.avatarUrl
                ? <img src={profile.avatarUrl} alt="avatar" style={{ width: '100%', height: '100%', objectFit: 'cover' }} />
                : initials}
            </div>
            <div style={{ flex: 1, minWidth: 200 }}>
              <div style={{ display: 'flex', alignItems: 'center', gap: '0.75rem', flexWrap: 'wrap' }}>
                <h2 style={{ margin: 0, fontSize: '1.25rem', fontWeight: 700 }}>{profile?.fullName}</h2>
                {profile && (
                  <span style={{
                    background: getRoleBadge(profile.role).color + '22',
                    color: getRoleBadge(profile.role).color,
                    padding: '2px 10px', borderRadius: 20, fontSize: '0.78rem', fontWeight: 600,
                    border: `1px solid ${getRoleBadge(profile.role).color}44`,
                  }}>
                    {getRoleBadge(profile.role).label}
                  </span>
                )}
              </div>
              <p style={{ color: 'var(--color-text-muted)', margin: '4px 0 0', fontSize: '0.9rem' }}>{profile?.email}</p>
              {profile?.phoneNumber && (
                <p style={{ color: 'var(--color-text-muted)', margin: '2px 0 0', fontSize: '0.85rem' }}>📞 {profile.phoneNumber}</p>
              )}
            </div>
            <div style={{ textAlign: 'right', fontSize: '0.8rem', color: 'var(--color-text-muted)' }}>
              <div>Tham gia {new Date(profile?.createdAt ?? '').toLocaleDateString('vi-VN')}</div>
              <div>Cập nhật {new Date(profile?.updatedAt ?? '').toLocaleDateString('vi-VN')}</div>
            </div>
          </div>

          {/* Tabs */}
          <div style={{ display: 'flex', gap: '0.5rem', borderBottom: '1px solid var(--color-border)' }}>
            {(['profile', 'security'] as Tab[]).map(t => (
              <button key={t} onClick={() => setTab(t)} style={{
                padding: '0.625rem 1.25rem', border: 'none', background: 'none', cursor: 'pointer',
                color: tab === t ? 'var(--color-primary)' : 'var(--color-text-muted)',
                fontWeight: tab === t ? 700 : 500, fontSize: '0.9rem',
                borderBottom: `2px solid ${tab === t ? 'var(--color-primary)' : 'transparent'}`,
                marginBottom: -1, transition: 'all 0.2s',
              }}>
                {t === 'profile' ? '👤 Thông tin cá nhân' : '🔒 Bảo mật'}
              </button>
            ))}
          </div>

          {/* Tab: Profile */}
          {tab === 'profile' && (
            <div className="card" style={{ padding: '2rem' }}>
              <h3 style={{ marginTop: 0, marginBottom: '1.5rem', fontSize: '1rem', fontWeight: 700 }}>Cập nhật thông tin</h3>
              <form onSubmit={handleUpdateProfile} style={{ display: 'grid', gap: '1.25rem' }}>
                <div>
                  <label style={{ display: 'block', marginBottom: 6, fontWeight: 600, fontSize: '0.875rem' }}>
                    Email <span style={{ color: 'var(--color-text-muted)', fontWeight: 400 }}>(không thể thay đổi)</span>
                  </label>
                  <input value={profile?.email ?? ''} disabled style={{
                    width: '100%', padding: '0.625rem 0.875rem', borderRadius: 8,
                    border: '1px solid var(--color-border)', background: 'var(--color-bg-tertiary)',
                    color: 'var(--color-text-muted)', fontSize: '0.9rem', boxSizing: 'border-box',
                  }} />
                </div>

                <div>
                  <label style={{ display: 'block', marginBottom: 6, fontWeight: 600, fontSize: '0.875rem' }}>
                    Họ và tên <span style={{ color: 'var(--color-danger)' }}>*</span>
                  </label>
                  <input
                    value={fullName} onChange={e => setFullName(e.target.value)}
                    placeholder="Nhập họ và tên đầy đủ" required
                    style={{
                      width: '100%', padding: '0.625rem 0.875rem', borderRadius: 8,
                      border: '1px solid var(--color-border)', background: 'var(--color-bg-secondary)',
                      color: 'var(--color-text)', fontSize: '0.9rem', boxSizing: 'border-box',
                    }}
                  />
                </div>

                <div>
                  <label style={{ display: 'block', marginBottom: 6, fontWeight: 600, fontSize: '0.875rem' }}>Số điện thoại</label>
                  <input
                    value={phone} onChange={e => setPhone(e.target.value)}
                    placeholder="VD: 0901234567" type="tel"
                    style={{
                      width: '100%', padding: '0.625rem 0.875rem', borderRadius: 8,
                      border: '1px solid var(--color-border)', background: 'var(--color-bg-secondary)',
                      color: 'var(--color-text)', fontSize: '0.9rem', boxSizing: 'border-box',
                    }}
                  />
                </div>

                <div>
                  <label style={{ display: 'block', marginBottom: 6, fontWeight: 600, fontSize: '0.875rem' }}>URL Avatar</label>
                  <div style={{ display: 'flex', gap: '0.75rem', alignItems: 'center' }}>
                    <input
                      value={avatarUrl} onChange={e => setAvatarUrl(e.target.value)}
                      placeholder="https://example.com/avatar.jpg" type="url"
                      style={{
                        flex: 1, padding: '0.625rem 0.875rem', borderRadius: 8,
                        border: '1px solid var(--color-border)', background: 'var(--color-bg-secondary)',
                        color: 'var(--color-text)', fontSize: '0.9rem',
                      }}
                    />
                    {avatarUrl && (
                      <img src={avatarUrl} alt="preview" onError={e => (e.currentTarget.style.display = 'none')}
                        style={{ width: 40, height: 40, borderRadius: '50%', objectFit: 'cover', border: '2px solid var(--color-border)' }} />
                    )}
                  </div>
                  <p style={{ margin: '4px 0 0', fontSize: '0.78rem', color: 'var(--color-text-muted)' }}>
                    Nhập URL hình ảnh công khai. Để trống để dùng chữ viết tắt.
                  </p>
                </div>

                <div style={{ display: 'flex', justifyContent: 'flex-end', paddingTop: '0.5rem' }}>
                  <button type="submit" disabled={saving} className="btn-primary" style={{ minWidth: 140 }}>
                    {saving ? '⏳ Đang lưu...' : '💾 Lưu thay đổi'}
                  </button>
                </div>
              </form>
            </div>
          )}

          {/* Tab: Security */}
          {tab === 'security' && (
            <div className="card" style={{ padding: '2rem' }}>
              <h3 style={{ marginTop: 0, marginBottom: 4, fontSize: '1rem', fontWeight: 700 }}>Đổi mật khẩu</h3>
              <p style={{ marginTop: 0, marginBottom: '1.5rem', fontSize: '0.875rem', color: 'var(--color-text-muted)' }}>
                Sau khi đổi mật khẩu, bạn sẽ được đăng xuất tự động.
              </p>

              <form onSubmit={handleChangePassword} style={{ display: 'grid', gap: '1.25rem', maxWidth: 480 }}>
                {/* Current Password */}
                <div>
                  <label style={{ display: 'block', marginBottom: 6, fontWeight: 600, fontSize: '0.875rem' }}>
                    Mật khẩu hiện tại <span style={{ color: 'var(--color-danger)' }}>*</span>
                  </label>
                  <div style={{ position: 'relative' }}>
                    <input
                      value={currentPwd} onChange={e => setCurrentPwd(e.target.value)}
                      type={showPwd ? 'text' : 'password'} required
                      placeholder="Nhập mật khẩu hiện tại"
                      style={{
                        width: '100%', padding: '0.625rem 2.5rem 0.625rem 0.875rem', borderRadius: 8,
                        border: '1px solid var(--color-border)', background: 'var(--color-bg-secondary)',
                        color: 'var(--color-text)', fontSize: '0.9rem', boxSizing: 'border-box',
                      }}
                    />
                  </div>
                </div>

                {/* New Password */}
                <div>
                  <label style={{ display: 'block', marginBottom: 6, fontWeight: 600, fontSize: '0.875rem' }}>
                    Mật khẩu mới <span style={{ color: 'var(--color-danger)' }}>*</span>
                  </label>
                  <input
                    value={newPwd} onChange={e => setNewPwd(e.target.value)}
                    type={showPwd ? 'text' : 'password'} required minLength={6}
                    placeholder="Ít nhất 6 ký tự"
                    style={{
                      width: '100%', padding: '0.625rem 0.875rem', borderRadius: 8,
                      border: `1px solid ${newPwd.length > 0 && newPwd.length < 6 ? 'var(--color-danger)' : 'var(--color-border)'}`,
                      background: 'var(--color-bg-secondary)', color: 'var(--color-text)',
                      fontSize: '0.9rem', boxSizing: 'border-box',
                    }}
                  />
                  {/* Password strength indicator */}
                  {newPwd.length > 0 && (
                    <div style={{ marginTop: 6, display: 'flex', gap: 4, alignItems: 'center' }}>
                      {[...Array(4)].map((_, i) => {
                        const strength = newPwd.length >= 12 ? 4 : newPwd.length >= 8 ? 3 : newPwd.length >= 6 ? 2 : 1;
                        const colors = ['', '#ef4444', '#f59e0b', '#3b82f6', '#10b981'];
                        return (
                          <div key={i} style={{
                            height: 4, flex: 1, borderRadius: 2,
                            background: i < strength ? colors[strength] : 'var(--color-border)',
                            transition: 'background 0.2s',
                          }} />
                        );
                      })}
                      <span style={{ fontSize: '0.75rem', color: 'var(--color-text-muted)', whiteSpace: 'nowrap' }}>
                        {newPwd.length >= 12 ? 'Rất mạnh' : newPwd.length >= 8 ? 'Mạnh' : newPwd.length >= 6 ? 'Trung bình' : 'Yếu'}
                      </span>
                    </div>
                  )}
                </div>

                {/* Confirm Password */}
                <div>
                  <label style={{ display: 'block', marginBottom: 6, fontWeight: 600, fontSize: '0.875rem' }}>
                    Xác nhận mật khẩu mới <span style={{ color: 'var(--color-danger)' }}>*</span>
                  </label>
                  <input
                    value={confirmPwd} onChange={e => setConfirmPwd(e.target.value)}
                    type={showPwd ? 'text' : 'password'} required
                    placeholder="Nhập lại mật khẩu mới"
                    style={{
                      width: '100%', padding: '0.625rem 0.875rem', borderRadius: 8,
                      border: `1px solid ${confirmPwd.length > 0 && confirmPwd !== newPwd ? 'var(--color-danger)' : 'var(--color-border)'}`,
                      background: 'var(--color-bg-secondary)', color: 'var(--color-text)',
                      fontSize: '0.9rem', boxSizing: 'border-box',
                    }}
                  />
                  {confirmPwd.length > 0 && confirmPwd !== newPwd && (
                    <p style={{ margin: '4px 0 0', fontSize: '0.78rem', color: 'var(--color-danger)' }}>
                      ⚠ Mật khẩu không khớp
                    </p>
                  )}
                </div>

                {/* Show/hide toggle */}
                <label style={{ display: 'flex', alignItems: 'center', gap: '0.5rem', cursor: 'pointer', fontSize: '0.875rem', color: 'var(--color-text-muted)' }}>
                  <input type="checkbox" checked={showPwd} onChange={e => setShowPwd(e.target.checked)} />
                  Hiện mật khẩu
                </label>

                <div style={{ display: 'flex', gap: '0.75rem', paddingTop: '0.5rem' }}>
                  <button type="button" onClick={() => { setCurrentPwd(''); setNewPwd(''); setConfirmPwd(''); }}
                    style={{
                      padding: '0.625rem 1.25rem', borderRadius: 8, border: '1px solid var(--color-border)',
                      background: 'transparent', color: 'var(--color-text-muted)', cursor: 'pointer', fontWeight: 600,
                    }}>
                    Hủy
                  </button>
                  <button type="submit" disabled={saving || newPwd !== confirmPwd} className="btn-primary" style={{ minWidth: 160 }}>
                    {saving ? '⏳ Đang xử lý...' : '🔐 Đổi mật khẩu'}
                  </button>
                </div>
              </form>

              {/* Security info */}
              <div style={{
                marginTop: '2rem', padding: '1rem 1.25rem', borderRadius: 10,
                background: 'var(--color-primary)11', border: '1px solid var(--color-primary)33',
              }}>
                <p style={{ margin: 0, fontSize: '0.85rem', color: 'var(--color-text-muted)', lineHeight: 1.6 }}>
                  🛡 <strong>Bảo mật tài khoản:</strong> Sử dụng mật khẩu mạnh ít nhất 8 ký tự, kết hợp chữ hoa, chữ thường và số.
                  Không chia sẻ mật khẩu với người khác.
                </p>
              </div>
            </div>
          )}
        </div>
      )}
    </div>
  );
}
