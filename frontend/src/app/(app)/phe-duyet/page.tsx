'use client';
import { useState, useEffect, useCallback } from 'react';
import { transactionsApi } from '@/lib/api';

interface Transaction {
  transactionId: number;
  propertyCode: string;
  propertyCommercialCode: string;
  subdivisionName: string;
  customerName: string;
  customerPhone: string;
  salesName: string;
  agreedPrice: number;
  discountAmount: number;
  finalPrice: number;
  status: string;
  contractNumber?: string;
  createdAt: string;
  approvedAt?: string;
}

function fmtMoney(v: number) {
  if (v >= 1_000_000_000) return `₫ ${(v / 1_000_000_000).toFixed(2)} tỷ`;
  if (v >= 1_000_000)     return `₫ ${(v / 1_000_000).toFixed(1)} tr`;
  return `₫ ${v.toLocaleString('vi-VN')}`;
}

export default function PheDuyetPage() {
  const [pending, setPending]   = useState<Transaction[]>([]);
  const [approved, setApproved] = useState<Transaction[]>([]);
  const [loading, setLoading]   = useState(true);
  const [processing, setProcessing] = useState<number | null>(null);
  const [tab, setTab]           = useState<'pending' | 'approved'>('pending');

  const fetchData = useCallback(async () => {
    setLoading(true);
    try {
      const [pendingRes, approvedRes] = await Promise.all([
        transactionsApi.list({ status: 'PendingApproval', pageSize: 50 }),
        transactionsApi.list({ status: 'Approved',        pageSize: 50 }),
      ]);
      setPending(pendingRes.data?.data?.items ?? []);
      setApproved(approvedRes.data?.data?.items ?? []);
    } catch (e) { console.error(e); }
    finally { setLoading(false); }
  }, []);

  useEffect(() => { fetchData(); }, [fetchData]);

  const handleDecision = async (id: number, decision: 'Approved' | 'Cancelled' | 'Completed') => {
    setProcessing(id);
    try {
      await transactionsApi.updateStatus(id, { decision });
      await fetchData();
    } catch (e) { console.error(e); }
    finally { setProcessing(null); }
  };

  const items = tab === 'pending' ? pending : approved;

  return (
    <>
      <div className="page-header">
        <div>
          <h1 style={{ fontSize: 18, fontWeight: 700 }}>✅ Phê duyệt Giao dịch</h1>
          <p style={{ fontSize: 12, color: 'var(--text-muted)' }}>Duyệt hoặc từ chối các giao dịch đang chờ xử lý</p>
        </div>
        <button className="btn btn-ghost btn-sm" onClick={fetchData}>🔄 Làm mới</button>
      </div>

      <div className="page-body">
        {/* Stats */}
        <div className="grid-4 mb-4">
          {[
            { label: 'Chờ phê duyệt',  value: String(pending.length),  color: 'gold',   icon: '⏳' },
            { label: 'Đã duyệt',        value: String(approved.length), color: 'green',  icon: '✅' },
            { label: 'GV chờ duyệt',    value: fmtMoney(pending.reduce((s, t) => s + t.finalPrice, 0)),   color: 'blue',   icon: '💰' },
            { label: 'GV đã duyệt',     value: fmtMoney(approved.reduce((s, t) => s + t.finalPrice, 0)),  color: 'purple', icon: '💎' },
          ].map(s => (
            <div key={s.label} className={`stat-card ${s.color}`}>
              <div style={{ fontSize: 24 }}>{s.icon}</div>
              <div className="stat-value" style={{ fontSize: s.value.includes('₫') ? '1rem' : undefined }}>{s.value}</div>
              <div className="stat-label">{s.label}</div>
            </div>
          ))}
        </div>

        {/* Tabs */}
        <div style={{ display: 'flex', gap: 4, marginBottom: '1rem' }}>
          {[
            { key: 'pending',  label: `⏳ Chờ duyệt (${pending.length})` },
            { key: 'approved', label: `✅ Đã duyệt (${approved.length})` },
          ].map(t => (
            <button key={t.key}
              className={`btn btn-sm ${tab === t.key ? 'btn-primary' : 'btn-ghost'}`}
              onClick={() => setTab(t.key as 'pending' | 'approved')}>
              {t.label}
            </button>
          ))}
        </div>

        {/* Table */}
        <div className="table-wrapper">
          {loading ? (
            <div style={{ textAlign: 'center', padding: '3rem', color: 'var(--text-muted)' }}>Đang tải...</div>
          ) : items.length === 0 ? (
            <div style={{ textAlign: 'center', padding: '3rem', color: 'var(--text-muted)' }}>
              <div style={{ fontSize: 48, marginBottom: 12 }}>{tab === 'pending' ? '🎉' : '📭'}</div>
              <div style={{ fontWeight: 600, marginBottom: 8 }}>
                {tab === 'pending' ? 'Không có giao dịch nào cần duyệt!' : 'Chưa có giao dịch đã duyệt.'}
              </div>
            </div>
          ) : (
            <table>
              <thead>
                <tr>
                  <th>#GD</th>
                  <th>Lô đất</th>
                  <th>Khách hàng</th>
                  <th>Sales</th>
                  <th style={{ textAlign: 'right' }}>Giá TT</th>
                  <th style={{ textAlign: 'right' }}>Giảm</th>
                  <th style={{ textAlign: 'right' }}>Thực thu</th>
                  <th>Ngày tạo</th>
                  {tab === 'pending' && <th>Thao tác</th>}
                  {tab === 'approved' && <th>Ngày duyệt</th>}
                </tr>
              </thead>
              <tbody>
                {items.map(t => (
                  <tr key={t.transactionId}>
                    <td style={{ fontWeight: 700, color: 'var(--accent-blue)' }}>#{t.transactionId}</td>
                    <td>
                      <div style={{ fontWeight: 700 }}>{t.propertyCommercialCode}</div>
                      <div style={{ fontSize: 11, color: 'var(--text-muted)' }}>{t.subdivisionName}</div>
                    </td>
                    <td>
                      <div style={{ fontWeight: 600 }}>{t.customerName}</div>
                      <div style={{ fontSize: 11, color: 'var(--text-muted)' }}>{t.customerPhone}</div>
                    </td>
                    <td style={{ fontSize: 12, color: 'var(--text-secondary)' }}>{t.salesName}</td>
                    <td style={{ textAlign: 'right', fontWeight: 600 }}>{fmtMoney(t.agreedPrice)}</td>
                    <td style={{ textAlign: 'right', fontSize: 12, color: 'var(--text-muted)' }}>
                      {t.discountAmount > 0 ? `-${fmtMoney(t.discountAmount)}` : '—'}
                    </td>
                    <td style={{ textAlign: 'right', fontWeight: 700, color: 'hsl(145 63% 42%)' }}>{fmtMoney(t.finalPrice)}</td>
                    <td style={{ fontSize: 12, color: 'var(--text-muted)' }}>{new Date(t.createdAt).toLocaleDateString('vi-VN')}</td>
                    {tab === 'pending' && (
                      <td>
                        <div className="flex gap-2">
                          <button
                            className="btn btn-accent btn-sm" style={{ fontSize: 11 }}
                            disabled={processing === t.transactionId}
                            onClick={() => handleDecision(t.transactionId, 'Approved')}
                          >
                            {processing === t.transactionId ? '...' : '✓ Duyệt'}
                          </button>
                          <button
                            className="btn btn-ghost btn-sm" style={{ fontSize: 11, color: 'hsl(0 84% 60%)' }}
                            disabled={processing === t.transactionId}
                            onClick={() => handleDecision(t.transactionId, 'Cancelled')}
                          >
                            ✗ Từ chối
                          </button>
                        </div>
                      </td>
                    )}
                    {tab === 'approved' && (
                      <td>
                        <div style={{ fontSize: 12, color: 'var(--text-muted)' }}>
                          {t.approvedAt ? new Date(t.approvedAt).toLocaleDateString('vi-VN') : '—'}
                        </div>
                        <button
                          className="btn btn-ghost btn-sm" style={{ fontSize: 10, marginTop: 4 }}
                          disabled={processing === t.transactionId}
                          onClick={() => handleDecision(t.transactionId, 'Completed')}
                        >
                          → Hoàn tất
                        </button>
                      </td>
                    )}
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </div>
      </div>
    </>
  );
}
