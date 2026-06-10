'use client';
import { useState, useEffect, useCallback, useRef } from 'react';
import { customersApi } from '@/lib/api';

interface Customer {
  customerId: number;
  fullName: string;
  phoneNumber: string;
  email?: string;
  leadStatus: string;
  priority: string;
  assignedSalesName?: string;
  interestedAreas?: string;
  createdAt: string;
}

interface PagedResult {
  items: Customer[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

const statusBadge: Record<string, string> = {
  New: 'badge-locked',
  Contacted: 'badge-reserved',
  Interested: 'badge-reserved',
  Negotiating: 'badge-deposited',
  Deposited: 'badge-available',
  ClosedWon: 'badge-sold',
  ClosedLost: 'badge-locked',
};
const statusLabel: Record<string, string> = {
  New: 'Mới', Contacted: 'Đã liên hệ', Interested: 'Quan tâm',
  Negotiating: 'Đang TT', Deposited: 'Đặt cọc', ClosedWon: 'Chốt ✓', ClosedLost: 'Hủy',
};
const priorityBadge: Record<string, string> = { Hot: 'badge-hot', Warm: 'badge-warm', Cold: 'badge-cold' };
const priorityLabel: Record<string, string> = { Hot: '🔥 Hot', Warm: '🌡️ Warm', Cold: '🧊 Cold' };

// ─── Create Customer Modal ────────────────────────────────────────────────────
function CreateCustomerModal({ onClose, onCreated }: { onClose: () => void; onCreated: () => void }) {
  const [form, setForm] = useState({ fullName: '', phoneNumber: '', email: '', notes: '' });
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setSaving(true);
    setError('');
    try {
      await customersApi.create({
        fullName: form.fullName,
        phoneNumber: form.phoneNumber,
        email: form.email || undefined,
        notes: form.notes || undefined,
        priority: 2,
      });
      onCreated();
      onClose();
    } catch (err: unknown) {
      const axiosErr = err as { response?: { data?: { message?: string } } };
      setError(axiosErr.response?.data?.message ?? 'Có lỗi xảy ra');
    } finally {
      setSaving(false);
    }
  };

  return (
    <div className="modal-backdrop" onClick={onClose}>
      <div className="modal" onClick={e => e.stopPropagation()} style={{ maxWidth: 520 }}>
        <div className="modal-header">
          <h2 style={{ fontSize: 16, fontWeight: 700 }}>+ Thêm Khách hàng mới</h2>
          <button className="modal-close" onClick={onClose}>✕</button>
        </div>
        <form onSubmit={handleSubmit} style={{ display: 'flex', flexDirection: 'column', gap: '1rem' }}>
          {error && (
            <div style={{ padding: '0.75rem', background: 'hsl(0 84% 60% / 0.1)', border: '1px solid hsl(0 84% 60% / 0.3)', borderRadius: 8, color: 'hsl(0 84% 60%)', fontSize: 13 }}>
              {error}
            </div>
          )}
          <div className="form-group">
            <label className="form-label">Họ tên *</label>
            <input className="form-input" required value={form.fullName} onChange={e => setForm(f => ({ ...f, fullName: e.target.value }))} placeholder="Nguyễn Văn A" />
          </div>
          <div className="form-group">
            <label className="form-label">Số điện thoại *</label>
            <input className="form-input" required value={form.phoneNumber} onChange={e => setForm(f => ({ ...f, phoneNumber: e.target.value }))} placeholder="090xxxxxxx" />
          </div>
          <div className="form-group">
            <label className="form-label">Email</label>
            <input className="form-input" type="email" value={form.email} onChange={e => setForm(f => ({ ...f, email: e.target.value }))} placeholder="email@gmail.com" />
          </div>
          <div className="form-group">
            <label className="form-label">Ghi chú</label>
            <textarea className="form-input" rows={3} value={form.notes} onChange={e => setForm(f => ({ ...f, notes: e.target.value }))} placeholder="Ghi chú về khách hàng..." style={{ resize: 'vertical' }} />
          </div>
          <div style={{ display: 'flex', gap: '0.75rem', justifyContent: 'flex-end' }}>
            <button type="button" className="btn btn-ghost" onClick={onClose}>Hủy</button>
            <button type="submit" className="btn btn-primary" disabled={saving}>
              {saving ? 'Đang lưu...' : 'Tạo khách hàng'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}

// ─── Main Page ────────────────────────────────────────────────────────────────
export default function KhachHangPage() {
  const [customers, setCustomers] = useState<Customer[]>([]);
  const [total, setTotal] = useState(0);
  const [page, setPage] = useState(1);
  const [totalPages, setTotalPages] = useState(1);
  const [search, setSearch] = useState('');
  const [statusFilter, setStatusFilter] = useState('');
  const [priorityFilter, setPriorityFilter] = useState('');
  const [loading, setLoading] = useState(true);
  const [showCreate, setShowCreate] = useState(false);
  const searchTimer = useRef<ReturnType<typeof setTimeout>>(null);

  const fetchCustomers = useCallback(async (p = 1) => {
    setLoading(true);
    try {
      const res = await customersApi.list({
        page: p,
        pageSize: 15,
        search: search || undefined,
        leadStatus: statusFilter || undefined,
        priority: priorityFilter || undefined,
      });
      const data: PagedResult = res.data?.data;
      setCustomers(data?.items ?? []);
      setTotal(data?.totalCount ?? 0);
      setTotalPages(data?.totalPages ?? 1);
      setPage(p);
    } catch (e) {
      console.error('Customers fetch error:', e);
    } finally {
      setLoading(false);
    }
  }, [search, statusFilter, priorityFilter]);

  useEffect(() => {
    if (searchTimer.current) clearTimeout(searchTimer.current);
    searchTimer.current = setTimeout(() => fetchCustomers(1), 300);
    return () => { if (searchTimer.current) clearTimeout(searchTimer.current); };
  }, [fetchCustomers]);

  const fmtDate = (d: string) => new Date(d).toLocaleDateString('vi-VN');

  // Aggregate stats from current data
  const hotCount = customers.filter(c => c.priority === 'Hot').length;
  const negotiatingCount = customers.filter(c => c.leadStatus === 'Negotiating').length;

  return (
    <>
      <div className="page-header">
        <div>
          <h1 style={{ fontSize: 18, fontWeight: 700 }}>👥 Quản lý Khách hàng (CRM)</h1>
          <p style={{ fontSize: 12, color: 'var(--text-muted)' }}>
            Theo dõi leads & lịch sử chăm sóc — {total} khách hàng
          </p>
        </div>
        <button className="btn btn-accent btn-sm" id="btn-add-customer" onClick={() => setShowCreate(true)}>
          + Thêm khách hàng
        </button>
      </div>

      <div className="page-body">
        {/* Stats */}
        <div className="grid-4 mb-4">
          {[
            { label: 'Tổng khách hàng', count: total, color: 'blue', icon: '👥' },
            { label: 'Hot Leads (trang này)', count: hotCount, color: 'gold', icon: '🔥' },
            { label: 'Đang thương thảo', count: negotiatingCount, color: 'purple', icon: '💬' },
            { label: 'Đã tải trang này', count: customers.length, color: 'green', icon: '📋' },
          ].map(s => (
            <div key={s.label} className={`stat-card ${s.color}`}>
              <div style={{ fontSize: 24 }}>{s.icon}</div>
              <div className="stat-value">{s.count}</div>
              <div className="stat-label">{s.label}</div>
            </div>
          ))}
        </div>

        {/* Filter bar */}
        <div className="filter-bar">
          <div className="search-bar" style={{ flex: 1 }}>
            <span>🔍</span>
            <input
              placeholder="Tìm theo tên, SĐT..."
              value={search}
              onChange={e => setSearch(e.target.value)}
            />
          </div>
          <select className="form-input" style={{ width: 175 }} value={statusFilter} onChange={e => setStatusFilter(e.target.value)}>
            <option value="">Tất cả trạng thái</option>
            <option value="New">Mới</option>
            <option value="Contacted">Đã liên hệ</option>
            <option value="Interested">Quan tâm</option>
            <option value="Negotiating">Đang thương thảo</option>
            <option value="Deposited">Đặt cọc</option>
            <option value="ClosedWon">Chốt thành công</option>
            <option value="ClosedLost">Hủy</option>
          </select>
          <select className="form-input" style={{ width: 140 }} value={priorityFilter} onChange={e => setPriorityFilter(e.target.value)}>
            <option value="">Mức độ ưu tiên</option>
            <option value="0">🔥 Hot</option>
            <option value="1">🌡️ Warm</option>
            <option value="2">🧊 Cold</option>
          </select>
        </div>

        {/* Table */}
        <div className="table-wrapper">
          {loading ? (
            <div style={{ textAlign: 'center', padding: '3rem', color: 'var(--text-muted)' }}>
              Đang tải dữ liệu...
            </div>
          ) : customers.length === 0 ? (
            <div style={{ textAlign: 'center', padding: '3rem', color: 'var(--text-muted)' }}>
              <div style={{ fontSize: 40, marginBottom: 12 }}>👤</div>
              <div style={{ fontWeight: 600, marginBottom: 8 }}>Chưa có khách hàng</div>
              <div style={{ fontSize: 13 }}>Nhấn &ldquo;+ Thêm khách hàng&rdquo; để bắt đầu.</div>
            </div>
          ) : (
            <table>
              <thead>
                <tr>
                  <th>Khách hàng</th>
                  <th>Liên hệ</th>
                  <th>Khu vực quan tâm</th>
                  <th>Sales phụ trách</th>
                  <th>Ưu tiên</th>
                  <th>Trạng thái</th>
                  <th>Ngày tạo</th>
                  <th></th>
                </tr>
              </thead>
              <tbody>
                {customers.map(c => (
                  <tr key={c.customerId}>
                    <td>
                      <div style={{ fontWeight: 600 }}>{c.fullName}</div>
                    </td>
                    <td>
                      <div style={{ fontSize: 13 }}>{c.phoneNumber}</div>
                      {c.email && <div style={{ fontSize: 11, color: 'var(--text-muted)' }}>{c.email}</div>}
                    </td>
                    <td><span style={{ color: 'var(--text-secondary)', fontSize: 12 }}>{c.interestedAreas || '—'}</span></td>
                    <td style={{ color: 'var(--text-secondary)', fontSize: 12 }}>{c.assignedSalesName || '—'}</td>
                    <td><span className={`badge ${priorityBadge[c.priority] || 'badge-locked'}`}>{priorityLabel[c.priority] || c.priority}</span></td>
                    <td><span className={`badge ${statusBadge[c.leadStatus] || 'badge-locked'}`}>{statusLabel[c.leadStatus] || c.leadStatus}</span></td>
                    <td style={{ color: 'var(--text-muted)', fontSize: 12 }}>{fmtDate(c.createdAt)}</td>
                    <td>
                      <div className="flex gap-2">
                        <button className="btn btn-ghost btn-sm">📞</button>
                        <button className="btn btn-ghost btn-sm">Chi tiết</button>
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </div>

        {/* Pagination */}
        {totalPages > 1 && (
          <div style={{ display: 'flex', justifyContent: 'center', alignItems: 'center', gap: '0.5rem', marginTop: '1rem' }}>
            <button className="btn btn-ghost btn-sm" disabled={page === 1} onClick={() => fetchCustomers(page - 1)}>← Trước</button>
            <span style={{ fontSize: 13, color: 'var(--text-muted)' }}>Trang {page} / {totalPages}</span>
            <button className="btn btn-ghost btn-sm" disabled={page === totalPages} onClick={() => fetchCustomers(page + 1)}>Sau →</button>
          </div>
        )}
      </div>

      {showCreate && (
        <CreateCustomerModal
          onClose={() => setShowCreate(false)}
          onCreated={() => fetchCustomers(1)}
        />
      )}
    </>
  );
}
