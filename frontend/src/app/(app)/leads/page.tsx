'use client';
import { useState, useEffect, useCallback } from 'react';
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

const KANBAN_COLS: { key: string; label: string; cls: string }[] = [
  { key: 'New',         label: '🆕 Mới',             cls: 'kanban-col-new'  },
  { key: 'Contacted',   label: '📞 Đã liên hệ',      cls: 'kanban-col-contacted' },
  { key: 'Interested',  label: '👀 Quan tâm',         cls: 'kanban-col-interested' },
  { key: 'Negotiating', label: '💬 Đang thương thảo', cls: 'kanban-col-negotiating' },
  { key: 'Deposited',   label: '🤝 Đặt cọc',          cls: 'kanban-col-deposited' },
  { key: 'ClosedWon',   label: '✅ Chốt thành công',  cls: 'kanban-col-won' },
];

const PRIORITY_BADGE: Record<string, string> = { Hot: 'badge-hot', Warm: 'badge-warm', Cold: 'badge-cold' };
const PRIORITY_ICON:  Record<string, string> = { Hot: '🔥', Warm: '🌡️', Cold: '🧊' };

// ─── Lead Card ────────────────────────────────────────────────────────────────
function LeadCard({ customer }: { customer: Customer }) {
  return (
    <div style={{
      background: 'var(--bg-secondary)',
      border: '1px solid var(--border-color)',
      borderRadius: 10,
      padding: '0.875rem',
      marginBottom: '0.5rem',
      cursor: 'pointer',
      transition: 'border-color 0.15s, transform 0.15s',
    }}
      onMouseEnter={e => { (e.currentTarget as HTMLDivElement).style.borderColor = 'var(--accent-blue)'; (e.currentTarget as HTMLDivElement).style.transform = 'translateY(-1px)'; }}
      onMouseLeave={e => { (e.currentTarget as HTMLDivElement).style.borderColor = 'var(--border-color)'; (e.currentTarget as HTMLDivElement).style.transform = 'none'; }}
    >
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', marginBottom: 6 }}>
        <div style={{ fontWeight: 700, fontSize: 13 }}>{customer.fullName}</div>
        <span className={`badge ${PRIORITY_BADGE[customer.priority]}`} style={{ fontSize: 10 }}>
          {PRIORITY_ICON[customer.priority]}
        </span>
      </div>
      <div style={{ fontSize: 12, color: 'var(--text-secondary)', marginBottom: 4 }}>{customer.phoneNumber}</div>
      {customer.email && <div style={{ fontSize: 11, color: 'var(--text-muted)', marginBottom: 4, whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis' }}>{customer.email}</div>}
      {customer.interestedAreas && (
        <div style={{ display: 'flex', gap: 4, flexWrap: 'wrap', marginTop: 6 }}>
          {customer.interestedAreas.split(',').map(a => (
            <span key={a} style={{ fontSize: 10, padding: '1px 6px', background: 'hsl(217 91% 60% / 0.15)', color: 'var(--accent-blue)', borderRadius: 4 }}>{a.trim()}</span>
          ))}
        </div>
      )}
      {customer.assignedSalesName && (
        <div style={{ marginTop: 8, fontSize: 11, color: 'var(--text-muted)' }}>👤 {customer.assignedSalesName}</div>
      )}
    </div>
  );
}

// ─── Main Page ─────────────────────────────────────────────────────────────────
export default function LeadsPage() {
  const [customers, setCustomers] = useState<Customer[]>([]);
  const [loading, setLoading] = useState(true);
  const [view, setView] = useState<'kanban' | 'list'>('kanban');
  const [search, setSearch] = useState('');

  const fetchAll = useCallback(async () => {
    setLoading(true);
    try {
      // Fetch all (pageSize 200) để hiển thị kanban
      const res = await customersApi.list({ pageSize: 200, search: search || undefined });
      setCustomers(res.data?.data?.items ?? []);
    } catch (e) { console.error(e); }
    finally { setLoading(false); }
  }, [search]);

  useEffect(() => {
    const t = setTimeout(fetchAll, 300);
    return () => clearTimeout(t);
  }, [fetchAll]);

  const byStatus = (status: string) => customers.filter(c => c.leadStatus === status);
  const hotCount  = customers.filter(c => c.priority === 'Hot').length;
  const newCount  = customers.filter(c => c.leadStatus === 'New').length;
  const wonCount  = customers.filter(c => c.leadStatus === 'ClosedWon').length;

  return (
    <>
      <div className="page-header">
        <div>
          <h1 style={{ fontSize: 18, fontWeight: 700 }}>🎯 Quản lý Leads</h1>
          <p style={{ fontSize: 12, color: 'var(--text-muted)' }}>
            Pipeline theo giai đoạn — {customers.length} leads
          </p>
        </div>
        <div className="flex gap-2">
          <button className={`btn btn-sm ${view === 'kanban' ? 'btn-primary' : 'btn-ghost'}`} onClick={() => setView('kanban')}>🗂️ Kanban</button>
          <button className={`btn btn-sm ${view === 'list' ? 'btn-primary' : 'btn-ghost'}`} onClick={() => setView('list')}>📋 Danh sách</button>
        </div>
      </div>

      <div className="page-body">
        {/* Stats */}
        <div className="grid-4 mb-4">
          {[
            { label: 'Tổng leads', value: String(customers.length), color: 'blue',   icon: '🎯' },
            { label: 'Hot leads',  value: String(hotCount),         color: 'gold',   icon: '🔥' },
            { label: 'Mới vào',   value: String(newCount),          color: 'purple', icon: '🆕' },
            { label: 'Đã chốt',   value: String(wonCount),          color: 'green',  icon: '✅' },
          ].map(s => (
            <div key={s.label} className={`stat-card ${s.color}`}>
              <div style={{ fontSize: 24 }}>{s.icon}</div>
              <div className="stat-value">{s.value}</div>
              <div className="stat-label">{s.label}</div>
            </div>
          ))}
        </div>

        {/* Search */}
        <div className="filter-bar" style={{ marginBottom: '1rem' }}>
          <div className="search-bar" style={{ flex: 1, maxWidth: 360 }}>
            <span>🔍</span>
            <input placeholder="Tìm theo tên, SĐT..." value={search} onChange={e => setSearch(e.target.value)} />
          </div>
        </div>

        {loading ? (
          <div style={{ textAlign: 'center', padding: '4rem', color: 'var(--text-muted)' }}>Đang tải...</div>
        ) : view === 'kanban' ? (
          /* ── Kanban Board ── */
          <div style={{ display: 'flex', gap: '0.875rem', overflowX: 'auto', paddingBottom: '1rem' }}>
            {KANBAN_COLS.map(col => {
              const items = byStatus(col.key);
              return (
                <div key={col.key} style={{
                  minWidth: 220, maxWidth: 240, flexShrink: 0,
                  background: 'var(--bg-tertiary)',
                  borderRadius: 12, padding: '0.875rem',
                  border: '1px solid var(--border-color)',
                }}>
                  <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '0.75rem' }}>
                    <div style={{ fontWeight: 700, fontSize: 12 }}>{col.label}</div>
                    <span style={{ background: 'var(--bg-secondary)', borderRadius: 20, padding: '1px 8px', fontSize: 11, fontWeight: 700 }}>{items.length}</span>
                  </div>
                  <div style={{ minHeight: 80 }}>
                    {items.map(c => <LeadCard key={c.customerId} customer={c} />)}
                    {items.length === 0 && (
                      <div style={{ textAlign: 'center', color: 'var(--text-muted)', fontSize: 12, padding: '1.5rem 0', opacity: 0.6 }}>Trống</div>
                    )}
                  </div>
                </div>
              );
            })}
          </div>
        ) : (
          /* ── List View ── */
          <div className="table-wrapper">
            <table>
              <thead>
                <tr>
                  <th>Khách hàng</th>
                  <th>Liên hệ</th>
                  <th>Giai đoạn</th>
                  <th>Ưu tiên</th>
                  <th>Khu vực</th>
                  <th>Sales</th>
                  <th>Ngày tạo</th>
                </tr>
              </thead>
              <tbody>
                {customers.map(c => (
                  <tr key={c.customerId}>
                    <td style={{ fontWeight: 600 }}>{c.fullName}</td>
                    <td>
                      <div style={{ fontSize: 13 }}>{c.phoneNumber}</div>
                      {c.email && <div style={{ fontSize: 11, color: 'var(--text-muted)' }}>{c.email}</div>}
                    </td>
                    <td><span className="badge badge-reserved">{KANBAN_COLS.find(k => k.key === c.leadStatus)?.label ?? c.leadStatus}</span></td>
                    <td><span className={`badge ${PRIORITY_BADGE[c.priority]}`}>{PRIORITY_ICON[c.priority]} {c.priority}</span></td>
                    <td style={{ fontSize: 12, color: 'var(--text-secondary)' }}>{c.interestedAreas ?? '—'}</td>
                    <td style={{ fontSize: 12, color: 'var(--text-muted)' }}>{c.assignedSalesName ?? '—'}</td>
                    <td style={{ fontSize: 12, color: 'var(--text-muted)' }}>{new Date(c.createdAt).toLocaleDateString('vi-VN')}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>
    </>
  );
}
