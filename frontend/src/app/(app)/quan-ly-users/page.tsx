'use client';
import { useEffect, useState, useCallback } from 'react';
import { useAuth } from '@/contexts/AuthContext';

interface UserItem {
  userId: number;
  fullName: string;
  email: string;
  phoneNumber?: string;
  role: string;
  roleId: number;
  isActive: boolean;
  createdAt: string;
  updatedAt: string;
}

interface Role { roleId: number; roleName: string; label: string; }

const ROLES: Role[] = [
  { roleId: 1, roleName: 'GiamDoc',   label: 'Giám Đốc' },
  { roleId: 2, roleName: 'QuanLy',    label: 'Quản Lý' },
  { roleId: 3, roleName: 'Sales',     label: 'Sales' },
  { roleId: 4, roleName: 'Marketing', label: 'Marketing' },
];

const ROLE_COLORS: Record<string, string> = {
  GiamDoc:   '#a78bfa',
  QuanLy:    '#60a5fa',
  Sales:     '#34d399',
  Marketing: '#f59e0b',
};

const ROLE_LABELS: Record<string, string> = {
  GiamDoc:   'Giám Đốc',
  QuanLy:    'Quản Lý',
  Sales:     'Sales',
  Marketing: 'Marketing',
};

type ModalMode = 'create' | 'edit' | 'reset-password' | null;

const emptyForm = { fullName: '', email: '', password: '', roleId: 3, phoneNumber: '' };

export default function QuanLyUsersPage() {
  const { user: currentUser } = useAuth();
  const [users, setUsers] = useState<UserItem[]>([]);
  const [loading, setLoading] = useState(true);
  const [search, setSearch] = useState('');
  const [filterRole, setFilterRole] = useState('');
  const [filterActive, setFilterActive] = useState('');
  const [modal, setModal] = useState<ModalMode>(null);
  const [selected, setSelected] = useState<UserItem | null>(null);
  const [form, setForm] = useState(emptyForm);
  const [newPwd, setNewPwd] = useState('');
  const [saving, setSaving] = useState(false);
  const [toast, setToast] = useState<{ msg: string; type: 'success' | 'error' } | null>(null);

  const isGiamDoc = currentUser?.role === 'GiamDoc';

  const showToast = (msg: string, type: 'success' | 'error') => {
    setToast({ msg, type });
    setTimeout(() => setToast(null), 4000);
  };

  const load = useCallback(async () => {
    try {
      const res = await fetch(`${process.env.NEXT_PUBLIC_API_URL}/api/v1/users`, {
        headers: { Authorization: `Bearer ${localStorage.getItem('access_token')}` },
      });
      const json = await res.json();
      setUsers(json.data ?? []);
    } catch { showToast('Không thể tải danh sách nhân viên.', 'error'); }
    finally { setLoading(false); }
  }, []);

  useEffect(() => { load(); }, [load]);

  const filtered = users.filter(u => {
    const q = search.toLowerCase();
    const matchSearch = !q || u.fullName.toLowerCase().includes(q) || u.email.toLowerCase().includes(q);
    const matchRole = !filterRole || u.role === filterRole;
    const matchActive = filterActive === '' || String(u.isActive) === filterActive;
    return matchSearch && matchRole && matchActive;
  });

  const openCreate = () => {
    setSelected(null);
    setForm(emptyForm);
    setModal('create');
  };

  const openEdit = (u: UserItem) => {
    setSelected(u);
    setForm({ fullName: u.fullName, email: u.email, password: '', roleId: u.roleId, phoneNumber: u.phoneNumber ?? '' });
    setModal('edit');
  };

  const openResetPwd = (u: UserItem) => { setSelected(u); setNewPwd(''); setModal('reset-password'); };

  const closeModal = () => { setModal(null); setSelected(null); };

  const handleSave = async (e: React.FormEvent) => {
    e.preventDefault();
    setSaving(true);
    const token = localStorage.getItem('access_token');
    const headers = { 'Content-Type': 'application/json', Authorization: `Bearer ${token}` };

    try {
      if (modal === 'create') {
        const res = await fetch(`${process.env.NEXT_PUBLIC_API_URL}/api/v1/users`, {
          method: 'POST', headers,
          body: JSON.stringify({ fullName: form.fullName, email: form.email, password: form.password, roleId: form.roleId, phoneNumber: form.phoneNumber || null }),
        });
        const json = await res.json();
        if (!json.success) throw new Error(json.message);
        showToast('Tạo tài khoản thành công!', 'success');
      } else if (modal === 'edit' && selected) {
        const res = await fetch(`${process.env.NEXT_PUBLIC_API_URL}/api/v1/users/${selected.userId}`, {
          method: 'PUT', headers,
          body: JSON.stringify({ fullName: form.fullName, email: form.email, roleId: form.roleId, phoneNumber: form.phoneNumber || null }),
        });
        const json = await res.json();
        if (!json.success) throw new Error(json.message);
        showToast('Cập nhật thành công!', 'success');
      }
      closeModal();
      load();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Có lỗi xảy ra.';
      showToast(msg, 'error');
    } finally { setSaving(false); }
  };

  const handleResetPwd = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selected || newPwd.length < 6) { showToast('Mật khẩu ít nhất 6 ký tự.', 'error'); return; }
    setSaving(true);
    try {
      const res = await fetch(`${process.env.NEXT_PUBLIC_API_URL}/api/v1/users/${selected.userId}/reset-password`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', Authorization: `Bearer ${localStorage.getItem('access_token')}` },
        body: JSON.stringify({ newPassword: newPwd }),
      });
      const json = await res.json();
      if (!json.success) throw new Error(json.message);
      showToast('Đặt lại mật khẩu thành công!', 'success');
      closeModal();
    } catch (err: unknown) {
      showToast(err instanceof Error ? err.message : 'Lỗi đặt lại mật khẩu.', 'error');
    } finally { setSaving(false); }
  };

  const handleToggle = async (u: UserItem) => {
    if (u.userId === Number(currentUser?.userId)) { showToast('Không thể tự khóa tài khoản của mình.', 'error'); return; }
    const action = u.isActive ? 'khóa' : 'kích hoạt';
    if (!confirm(`Bạn có chắc muốn ${action} tài khoản "${u.fullName}"?`)) return;
    try {
      const res = await fetch(`${process.env.NEXT_PUBLIC_API_URL}/api/v1/users/${u.userId}/toggle-active`, {
        method: 'PATCH',
        headers: { 'Content-Type': 'application/json', Authorization: `Bearer ${localStorage.getItem('access_token')}` },
        body: JSON.stringify(!u.isActive),
      });
      const json = await res.json();
      if (!json.success) throw new Error(json.message);
      showToast(json.message ?? 'Thành công!', 'success');
      load();
    } catch (err: unknown) {
      showToast(err instanceof Error ? err.message : 'Lỗi cập nhật trạng thái.', 'error');
    }
  };

  const stats = {
    total: users.length,
    active: users.filter(u => u.isActive).length,
    locked: users.filter(u => !u.isActive).length,
  };

  return (
    <div style={{ padding: '1.5rem' }}>
      {/* Toast */}
      {toast && (
        <div style={{
          position: 'fixed', top: 24, right: 24, zIndex: 9999,
          background: toast.type === 'success' ? '#10b981' : '#ef4444',
          color: '#fff', padding: '0.875rem 1.5rem', borderRadius: 12,
          boxShadow: '0 8px 32px rgba(0,0,0,0.25)', fontWeight: 600,
        }}>
          {toast.type === 'success' ? '✅' : '❌'} {toast.msg}
        </div>
      )}

      {/* Header */}
      <div style={{ display: 'flex', alignItems: 'flex-start', justifyContent: 'space-between', marginBottom: '1.5rem', flexWrap: 'wrap', gap: '1rem' }}>
        <div>
          <h1 style={{ fontSize: '1.5rem', fontWeight: 700, margin: 0 }}>Quản lý nhân viên</h1>
          <p style={{ color: 'var(--color-text-muted)', marginTop: 4 }}>Tạo, chỉnh sửa, khóa tài khoản nhân viên trong hệ thống</p>
        </div>
        <button onClick={openCreate} className="btn-primary" style={{ display: 'flex', alignItems: 'center', gap: 6 }}>
          ＋ Tạo tài khoản
        </button>
      </div>

      {/* Stats */}
      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(3, 1fr)', gap: '1rem', marginBottom: '1.5rem' }}>
        {[
          { label: 'Tổng nhân viên', value: stats.total, color: '#60a5fa', icon: '👥' },
          { label: 'Đang hoạt động', value: stats.active, color: '#34d399', icon: '✅' },
          { label: 'Đã khóa', value: stats.locked, color: '#f87171', icon: '🔒' },
        ].map(s => (
          <div key={s.label} className="card" style={{ padding: '1rem 1.25rem', display: 'flex', alignItems: 'center', gap: '1rem' }}>
            <div style={{ fontSize: '1.75rem' }}>{s.icon}</div>
            <div>
              <div style={{ fontSize: '1.5rem', fontWeight: 700, color: s.color }}>{s.value}</div>
              <div style={{ fontSize: '0.8rem', color: 'var(--color-text-muted)' }}>{s.label}</div>
            </div>
          </div>
        ))}
      </div>

      {/* Filters */}
      <div className="card" style={{ padding: '1rem', marginBottom: '1rem', display: 'flex', gap: '0.75rem', flexWrap: 'wrap', alignItems: 'center' }}>
        <input
          value={search} onChange={e => setSearch(e.target.value)}
          placeholder="🔍 Tìm tên, email..."
          style={{ flex: 1, minWidth: 200, padding: '0.5rem 0.875rem', borderRadius: 8, border: '1px solid var(--color-border)', background: 'var(--color-bg-secondary)', color: 'var(--color-text)', fontSize: '0.875rem' }}
        />
        <select value={filterRole} onChange={e => setFilterRole(e.target.value)}
          style={{ padding: '0.5rem 0.875rem', borderRadius: 8, border: '1px solid var(--color-border)', background: 'var(--color-bg-secondary)', color: 'var(--color-text)', fontSize: '0.875rem' }}>
          <option value="">Tất cả vai trò</option>
          {ROLES.map(r => <option key={r.roleId} value={r.roleName}>{r.label}</option>)}
        </select>
        <select value={filterActive} onChange={e => setFilterActive(e.target.value)}
          style={{ padding: '0.5rem 0.875rem', borderRadius: 8, border: '1px solid var(--color-border)', background: 'var(--color-bg-secondary)', color: 'var(--color-text)', fontSize: '0.875rem' }}>
          <option value="">Tất cả trạng thái</option>
          <option value="true">Đang hoạt động</option>
          <option value="false">Đã khóa</option>
        </select>
      </div>

      {/* Table */}
      <div className="card" style={{ overflow: 'hidden' }}>
        {loading ? (
          <div style={{ padding: '3rem', textAlign: 'center', color: 'var(--color-text-muted)' }}>Đang tải...</div>
        ) : (
          <table style={{ width: '100%', borderCollapse: 'collapse' }}>
            <thead>
              <tr style={{ borderBottom: '1px solid var(--color-border)', background: 'var(--color-bg-tertiary)' }}>
                {['Nhân viên', 'Vai trò', 'Điện thoại', 'Trạng thái', 'Ngày tạo', 'Thao tác'].map(h => (
                  <th key={h} style={{ padding: '0.75rem 1rem', textAlign: 'left', fontSize: '0.8rem', fontWeight: 700, color: 'var(--color-text-muted)', textTransform: 'uppercase' }}>{h}</th>
                ))}
              </tr>
            </thead>
            <tbody>
              {filtered.length === 0 ? (
                <tr><td colSpan={6} style={{ padding: '2rem', textAlign: 'center', color: 'var(--color-text-muted)' }}>Không có dữ liệu</td></tr>
              ) : filtered.map(u => (
                <tr key={u.userId} style={{ borderBottom: '1px solid var(--color-border)', opacity: u.isActive ? 1 : 0.55 }}>
                  <td style={{ padding: '0.875rem 1rem' }}>
                    <div style={{ display: 'flex', alignItems: 'center', gap: '0.75rem' }}>
                      <div style={{
                        width: 36, height: 36, borderRadius: '50%',
                        background: `linear-gradient(135deg, ${ROLE_COLORS[u.role] ?? '#60a5fa'}, #1e1b4b)`,
                        display: 'flex', alignItems: 'center', justifyContent: 'center',
                        fontSize: 13, fontWeight: 700, flexShrink: 0,
                      }}>
                        {u.fullName.split(' ').slice(-2).map(w => w[0]).join('').toUpperCase()}
                      </div>
                      <div>
                        <div style={{ fontWeight: 600, fontSize: '0.9rem' }}>{u.fullName}</div>
                        <div style={{ fontSize: '0.78rem', color: 'var(--color-text-muted)' }}>{u.email}</div>
                      </div>
                    </div>
                  </td>
                  <td style={{ padding: '0.875rem 1rem' }}>
                    <span style={{
                      background: `${ROLE_COLORS[u.role] ?? '#60a5fa'}22`,
                      color: ROLE_COLORS[u.role] ?? '#60a5fa',
                      padding: '3px 10px', borderRadius: 20, fontSize: '0.78rem', fontWeight: 600,
                      border: `1px solid ${ROLE_COLORS[u.role] ?? '#60a5fa'}44`,
                    }}>
                      {ROLE_LABELS[u.role] ?? u.role}
                    </span>
                  </td>
                  <td style={{ padding: '0.875rem 1rem', fontSize: '0.85rem', color: 'var(--color-text-muted)' }}>
                    {u.phoneNumber ?? '—'}
                  </td>
                  <td style={{ padding: '0.875rem 1rem' }}>
                    <span style={{
                      background: u.isActive ? '#10b98122' : '#ef444422',
                      color: u.isActive ? '#10b981' : '#ef4444',
                      padding: '3px 10px', borderRadius: 20, fontSize: '0.78rem', fontWeight: 600,
                    }}>
                      {u.isActive ? '🟢 Hoạt động' : '🔴 Đã khóa'}
                    </span>
                  </td>
                  <td style={{ padding: '0.875rem 1rem', fontSize: '0.8rem', color: 'var(--color-text-muted)' }}>
                    {new Date(u.createdAt).toLocaleDateString('vi-VN')}
                  </td>
                  <td style={{ padding: '0.875rem 1rem' }}>
                    <div style={{ display: 'flex', gap: '0.5rem', flexWrap: 'wrap' }}>
                      <button onClick={() => openEdit(u)} style={{
                        padding: '4px 10px', borderRadius: 6, border: '1px solid var(--color-border)',
                        background: 'transparent', color: '#60a5fa', cursor: 'pointer', fontSize: '0.78rem',
                      }}>✏️ Sửa</button>
                      {isGiamDoc && (
                        <button onClick={() => openResetPwd(u)} style={{
                          padding: '4px 10px', borderRadius: 6, border: '1px solid var(--color-border)',
                          background: 'transparent', color: '#f59e0b', cursor: 'pointer', fontSize: '0.78rem',
                        }}>🔑 Reset mật khẩu</button>
                      )}
                      <button onClick={() => handleToggle(u)} style={{
                        padding: '4px 10px', borderRadius: 6, border: '1px solid var(--color-border)',
                        background: 'transparent',
                        color: u.isActive ? '#ef4444' : '#10b981',
                        cursor: u.userId === Number(currentUser?.userId) ? 'not-allowed' : 'pointer',
                        fontSize: '0.78rem', opacity: u.userId === Number(currentUser?.userId) ? 0.4 : 1,
                      }}>
                        {u.isActive ? '🔒 Khóa' : '🔓 Mở khóa'}
                      </button>
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>

      {/* Modal Create/Edit */}
      {(modal === 'create' || modal === 'edit') && (
        <div style={{ position: 'fixed', inset: 0, background: 'rgba(0,0,0,0.6)', display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 1000 }}>
          <div className="card" style={{ width: '100%', maxWidth: 500, padding: '2rem', margin: '1rem' }}>
            <h3 style={{ margin: '0 0 1.5rem', fontWeight: 700 }}>
              {modal === 'create' ? '＋ Tạo tài khoản mới' : `✏️ Chỉnh sửa — ${selected?.fullName}`}
            </h3>
            <form onSubmit={handleSave} style={{ display: 'grid', gap: '1rem' }}>
              {[
                { label: 'Họ và tên *', key: 'fullName', type: 'text', placeholder: 'Nguyễn Văn A' },
                { label: 'Email *', key: 'email', type: 'email', placeholder: 'email@phuongnam.vn' },
                { label: 'Số điện thoại', key: 'phoneNumber', type: 'tel', placeholder: '0901234567' },
              ].map(f => (
                <div key={f.key}>
                  <label style={{ display: 'block', marginBottom: 5, fontWeight: 600, fontSize: '0.85rem' }}>{f.label}</label>
                  <input
                    type={f.type} placeholder={f.placeholder} required={f.label.includes('*')}
                    value={form[f.key as keyof typeof form] as string}
                    onChange={e => setForm(p => ({ ...p, [f.key]: e.target.value }))}
                    style={{ width: '100%', padding: '0.6rem 0.875rem', borderRadius: 8, border: '1px solid var(--color-border)', background: 'var(--color-bg-secondary)', color: 'var(--color-text)', fontSize: '0.9rem', boxSizing: 'border-box' }}
                  />
                </div>
              ))}
              {modal === 'create' && (
                <div>
                  <label style={{ display: 'block', marginBottom: 5, fontWeight: 600, fontSize: '0.85rem' }}>Mật khẩu * (ít nhất 6 ký tự)</label>
                  <input type="password" required minLength={6} placeholder="••••••••"
                    value={form.password} onChange={e => setForm(p => ({ ...p, password: e.target.value }))}
                    style={{ width: '100%', padding: '0.6rem 0.875rem', borderRadius: 8, border: '1px solid var(--color-border)', background: 'var(--color-bg-secondary)', color: 'var(--color-text)', fontSize: '0.9rem', boxSizing: 'border-box' }}
                  />
                </div>
              )}
              <div>
                <label style={{ display: 'block', marginBottom: 5, fontWeight: 600, fontSize: '0.85rem' }}>Vai trò *</label>
                <select required value={form.roleId} onChange={e => setForm(p => ({ ...p, roleId: Number(e.target.value) }))}
                  style={{ width: '100%', padding: '0.6rem 0.875rem', borderRadius: 8, border: '1px solid var(--color-border)', background: 'var(--color-bg-secondary)', color: 'var(--color-text)', fontSize: '0.9rem' }}>
                  {ROLES.map(r => <option key={r.roleId} value={r.roleId}>{r.label}</option>)}
                </select>
              </div>
              <div style={{ display: 'flex', gap: '0.75rem', paddingTop: '0.5rem', justifyContent: 'flex-end' }}>
                <button type="button" onClick={closeModal} style={{ padding: '0.6rem 1.25rem', borderRadius: 8, border: '1px solid var(--color-border)', background: 'transparent', color: 'var(--color-text-muted)', cursor: 'pointer' }}>Hủy</button>
                <button type="submit" disabled={saving} className="btn-primary">
                  {saving ? 'Đang lưu...' : modal === 'create' ? 'Tạo tài khoản' : 'Lưu thay đổi'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}

      {/* Modal Reset Password */}
      {modal === 'reset-password' && selected && (
        <div style={{ position: 'fixed', inset: 0, background: 'rgba(0,0,0,0.6)', display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 1000 }}>
          <div className="card" style={{ width: '100%', maxWidth: 420, padding: '2rem', margin: '1rem' }}>
            <h3 style={{ margin: '0 0 0.5rem', fontWeight: 700 }}>🔑 Đặt lại mật khẩu</h3>
            <p style={{ color: 'var(--color-text-muted)', fontSize: '0.875rem', marginBottom: '1.25rem' }}>
              Tài khoản: <strong>{selected.fullName}</strong> ({selected.email})
            </p>
            <form onSubmit={handleResetPwd} style={{ display: 'grid', gap: '1rem' }}>
              <div>
                <label style={{ display: 'block', marginBottom: 5, fontWeight: 600, fontSize: '0.85rem' }}>Mật khẩu mới * (ít nhất 6 ký tự)</label>
                <input type="password" required minLength={6} placeholder="••••••••"
                  value={newPwd} onChange={e => setNewPwd(e.target.value)}
                  style={{ width: '100%', padding: '0.6rem 0.875rem', borderRadius: 8, border: '1px solid var(--color-border)', background: 'var(--color-bg-secondary)', color: 'var(--color-text)', fontSize: '0.9rem', boxSizing: 'border-box' }}
                />
              </div>
              <div style={{ background: '#f59e0b11', border: '1px solid #f59e0b33', borderRadius: 8, padding: '0.75rem 1rem', fontSize: '0.82rem', color: '#f59e0b' }}>
                ⚠️ Nhân viên sẽ bị đăng xuất ngay và phải dùng mật khẩu mới để đăng nhập lại.
              </div>
              <div style={{ display: 'flex', gap: '0.75rem', justifyContent: 'flex-end' }}>
                <button type="button" onClick={closeModal} style={{ padding: '0.6rem 1.25rem', borderRadius: 8, border: '1px solid var(--color-border)', background: 'transparent', color: 'var(--color-text-muted)', cursor: 'pointer' }}>Hủy</button>
                <button type="submit" disabled={saving} style={{ padding: '0.6rem 1.25rem', borderRadius: 8, border: 'none', background: '#f59e0b', color: '#000', fontWeight: 700, cursor: 'pointer' }}>
                  {saving ? 'Đang xử lý...' : 'Đặt lại mật khẩu'}
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
