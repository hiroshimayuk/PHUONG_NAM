'use client';
import { useState, useEffect, useCallback } from 'react';
import { commissionsApi } from '@/lib/api';

interface Commission {
  commissionId: number;
  transactionId: number;
  salesName: string;
  propertyCode: string;
  subdivisionName: string;
  customerName: string;
  transactionValue: number;
  commissionRate: number;
  commissionAmount: number;
  status: string;
  paidAt?: string;
  createdAt: string;
}

const STATUS_BADGE: Record<string, { cls: string; label: string }> = {
  PENDING: { cls: 'badge-reserved', label: '⏳ Chờ thanh toán' },
  PAID:    { cls: 'badge-sold',     label: '✅ Đã trả' },
  HOLD:    { cls: 'badge-locked',   label: '🔒 Tạm giữ' },
};

function fmtMoney(v: number) {
  if (v >= 1_000_000_000) return `₫ ${(v / 1_000_000_000).toFixed(2)} tỷ`;
  if (v >= 1_000_000)     return `₫ ${(v / 1_000_000).toFixed(1)} tr`;
  return `₫ ${v.toLocaleString('vi-VN')}`;
}

export default function HoaHongPage() {
  const [items, setItems] = useState<Commission[]>([]);
  const [total, setTotal] = useState(0);
  const [page, setPage] = useState(1);
  const [totalPages, setTotalPages] = useState(1);
  const [loading, setLoading] = useState(true);

  const fetch = useCallback(async (p = 1) => {
    setLoading(true);
    try {
      const res = await commissionsApi.list({ page: p, pageSize: 15 });
      const data = res.data?.data;
      setItems(data?.items ?? []);
      setTotal(data?.totalCount ?? 0);
      setTotalPages(data?.totalPages ?? 1);
      setPage(p);
    } catch (e) { console.error(e); }
    finally { setLoading(false); }
  }, []);

  useEffect(() => { fetch(1); }, [fetch]);

  const totalCommission  = items.reduce((s, c) => s + c.commissionAmount, 0);
  const pendingAmount    = items.filter(c => c.status === 'PENDING').reduce((s, c) => s + c.commissionAmount, 0);
  const paidAmount       = items.filter(c => c.status === 'PAID').reduce((s, c) => s + c.commissionAmount, 0);
  const avgRate          = items.length > 0
    ? (items.reduce((s, c) => s + c.commissionRate, 0) / items.length * 100).toFixed(1)
    : '0';

  return (
    <>
      <div className="page-header">
        <div>
          <h1 style={{ fontSize: 18, fontWeight: 700 }}>💰 Hoa hồng & KPI Sales</h1>
          <p style={{ fontSize: 12, color: 'var(--text-muted)' }}>
            Theo dõi hoa hồng từng giao dịch — Tổng {total} bản ghi
          </p>
        </div>
      </div>

      <div className="page-body">
        {/* Stats */}
        <div className="grid-4 mb-4">
          {[
            { label: 'Tổng hoa hồng (trang)',  value: fmtMoney(totalCommission), color: 'blue',   icon: '💰' },
            { label: 'Chờ thanh toán',          value: fmtMoney(pendingAmount),   color: 'gold',   icon: '⏳' },
            { label: 'Đã trả',                  value: fmtMoney(paidAmount),      color: 'green',  icon: '✅' },
            { label: 'Tỷ lệ TB',               value: `${avgRate}%`,             color: 'purple', icon: '📊' },
          ].map(s => (
            <div key={s.label} className={`stat-card ${s.color}`}>
              <div style={{ fontSize: 24 }}>{s.icon}</div>
              <div className="stat-value" style={{ fontSize: '1.1rem' }}>{s.value}</div>
              <div className="stat-label">{s.label}</div>
            </div>
          ))}
        </div>

        {/* Table */}
        <div className="card" style={{ padding: 0 }}>
          <div style={{ padding: '1rem 1.25rem', borderBottom: '1px solid var(--border-color)', display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
            <h2 style={{ fontSize: 14, fontWeight: 700 }}>Danh sách hoa hồng</h2>
            <button className="btn btn-ghost btn-sm" onClick={() => fetch(page)}>🔄 Làm mới</button>
          </div>
          <div className="table-wrapper">
            {loading ? (
              <div style={{ textAlign: 'center', padding: '3rem', color: 'var(--text-muted)' }}>Đang tải...</div>
            ) : items.length === 0 ? (
              <div style={{ textAlign: 'center', padding: '3rem', color: 'var(--text-muted)' }}>
                <div style={{ fontSize: 48, marginBottom: 12 }}>💸</div>
                <div style={{ fontWeight: 600, marginBottom: 8 }}>Chưa có hoa hồng</div>
                <div style={{ fontSize: 13 }}>Hoa hồng sẽ được tạo tự động khi có giao dịch.</div>
              </div>
            ) : (
              <table>
                <thead>
                  <tr>
                    <th>#GD</th>
                    <th>Sales</th>
                    <th>Lô đất</th>
                    <th>Khách hàng</th>
                    <th style={{ textAlign: 'right' }}>Giá TT</th>
                    <th style={{ textAlign: 'center' }}>Tỷ lệ</th>
                    <th style={{ textAlign: 'right' }}>Hoa hồng</th>
                    <th>Trạng thái</th>
                    <th>Ngày tạo</th>
                  </tr>
                </thead>
                <tbody>
                  {items.map(c => {
                    const sb = STATUS_BADGE[c.status] ?? { cls: 'badge-locked', label: c.status };
                    return (
                      <tr key={c.commissionId}>
                        <td style={{ fontWeight: 700, color: 'var(--accent-blue)' }}>#{c.transactionId}</td>
                        <td>
                          <div style={{ fontWeight: 600 }}>{c.salesName}</div>
                        </td>
                        <td>
                          <div style={{ fontWeight: 600 }}>{c.propertyCode}</div>
                          <div style={{ fontSize: 11, color: 'var(--text-muted)' }}>{c.subdivisionName}</div>
                        </td>
                        <td style={{ color: 'var(--text-secondary)', fontSize: 13 }}>{c.customerName}</td>
                        <td style={{ textAlign: 'right', fontWeight: 600 }}>{fmtMoney(c.transactionValue)}</td>
                        <td style={{ textAlign: 'center' }}>
                          <span className="badge badge-reserved">{(c.commissionRate * 100).toFixed(1)}%</span>
                        </td>
                        <td style={{ textAlign: 'right', fontWeight: 700, color: 'hsl(145 63% 42%)' }}>
                          {fmtMoney(c.commissionAmount)}
                        </td>
                        <td><span className={`badge ${sb.cls}`}>{sb.label}</span></td>
                        <td style={{ fontSize: 12, color: 'var(--text-muted)' }}>
                          {new Date(c.createdAt).toLocaleDateString('vi-VN')}
                        </td>
                      </tr>
                    );
                  })}
                </tbody>
              </table>
            )}
          </div>
          {totalPages > 1 && (
            <div style={{ display: 'flex', justifyContent: 'center', gap: '0.5rem', padding: '1rem', borderTop: '1px solid var(--border-color)' }}>
              <button className="btn btn-ghost btn-sm" disabled={page === 1} onClick={() => fetch(page - 1)}>← Trước</button>
              <span style={{ fontSize: 13, color: 'var(--text-muted)', lineHeight: '32px' }}>Trang {page} / {totalPages}</span>
              <button className="btn btn-ghost btn-sm" disabled={page === totalPages} onClick={() => fetch(page + 1)}>Sau →</button>
            </div>
          )}
        </div>
      </div>
    </>
  );
}
