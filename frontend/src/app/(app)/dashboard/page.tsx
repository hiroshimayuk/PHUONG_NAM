'use client';
import { useState, useEffect, useCallback } from 'react';
import { propertiesApi, customersApi } from '@/lib/api';

interface PropertyStats {
  subdivisionId: number;
  subdivisionName: string;
  total: number;
  available: number;
  reserved: number;
  deposited: number;
  sold: number;
  totalRevenue: number;
}

const PIPELINE = [
  { label: 'Leads mới', color: '#6b7280' },
  { label: 'Đang tư vấn', color: '#d97706' },
  { label: 'Đặt cọc', color: '#7c3aed' },
  { label: 'Ký hợp đồng', color: '#2563a8' },
  { label: 'Hoàn tất', color: '#16a34a' },
];

export default function DashboardPage() {
  const [period, setPeriod] = useState('month');
  const [stats, setStats] = useState<PropertyStats[]>([]);
  const [loadingStats, setLoadingStats] = useState(true);
  const [customerCount, setCustomerCount] = useState<number | null>(null);

  const fetchData = useCallback(async () => {
    setLoadingStats(true);
    try {
      const [statsRes, custRes] = await Promise.all([
        propertiesApi.statistics(),
        customersApi.list({ pageSize: 1 }),
      ]);
      setStats(statsRes.data?.data ?? []);
      setCustomerCount(custRes.data?.data?.totalCount ?? null);
    } catch (e) {
      console.error('Dashboard fetch error:', e);
    } finally {
      setLoadingStats(false);
    }
  }, []);

  useEffect(() => { fetchData(); }, [fetchData]);

  // Aggregate stats across subdivisions
  const totals = stats.reduce(
    (acc, s) => ({
      total: acc.total + s.total,
      available: acc.available + s.available,
      reserved: acc.reserved + s.reserved,
      deposited: acc.deposited + s.deposited,
      sold: acc.sold + s.sold,
      revenue: acc.revenue + s.totalRevenue,
    }),
    { total: 0, available: 0, reserved: 0, deposited: 0, sold: 0, revenue: 0 }
  );

  const fmtRevenue = (v: number) => {
    if (v >= 1_000_000_000) return `₫ ${(v / 1_000_000_000).toFixed(1)} tỷ`;
    if (v >= 1_000_000) return `₫ ${(v / 1_000_000).toFixed(0)} tr`;
    return `₫ ${v.toLocaleString('vi-VN')}`;
  };

  const statCards = [
    { label: 'Tổng doanh thu', value: loadingStats ? '—' : fmtRevenue(totals.revenue), color: 'blue', icon: '💰', sub: 'từ giao dịch đã hoàn tất' },
    { label: 'Lô đang Available', value: loadingStats ? '—' : String(totals.available), color: 'green', icon: '🏘️', sub: `/ ${totals.total} tổng lô` },
    { label: 'Đặt cọc / Đặt chỗ', value: loadingStats ? '—' : `${totals.deposited + totals.reserved}`, color: 'gold', icon: '📝', sub: `${totals.deposited} cọc • ${totals.reserved} chỗ` },
    { label: 'Khách hàng', value: customerCount !== null ? String(customerCount) : '—', color: 'purple', icon: '👥', sub: 'trong hệ thống' },
  ];

  return (
    <>
      <div className="page-header">
        <div>
          <h1 style={{ fontSize: 18, fontWeight: 700 }}>Dashboard</h1>
          <p style={{ fontSize: 12, color: 'var(--text-muted)' }}>
            Tổng quan hệ thống — Cập nhật: hôm nay
          </p>
        </div>
        <div className="flex gap-2">
          {['week', 'month', 'quarter', 'year'].map(p => (
            <button key={p} onClick={() => setPeriod(p)}
              className={`btn btn-sm ${period === p ? 'btn-primary' : 'btn-ghost'}`}>
              {p === 'week' ? 'Tuần' : p === 'month' ? 'Tháng' : p === 'quarter' ? 'Quý' : 'Năm'}
            </button>
          ))}
        </div>
      </div>

      <div className="page-body">
        {/* Stat Cards */}
        <div className="grid-4 mb-4">
          {statCards.map(s => (
            <div key={s.label} className={`stat-card ${s.color}`}>
              <div style={{ fontSize: 28, marginBottom: 8 }}>{s.icon}</div>
              <div className="stat-value">{s.value}</div>
              <div className="stat-label">{s.label}</div>
              <div className="stat-change" style={{ color: 'var(--text-muted)', fontSize: 11 }}>
                {s.sub}
              </div>
            </div>
          ))}
        </div>

        <div className="grid-2 mb-4" style={{ gridTemplateColumns: '1.6fr 1fr' }}>
          {/* Sales Pipeline — mock (sẽ kết nối khi có transaction API) */}
          <div className="card">
            <div className="flex-between mb-4">
              <h2 style={{ fontSize: 15, fontWeight: 700 }}>Sales Pipeline</h2>
              <span style={{ fontSize: 12, color: 'var(--text-muted)' }}>Từ DB thực — coming soon</span>
            </div>
            {PIPELINE.map((stage, i) => {
              // Rough mapping from real data
              const counts = [customerCount ?? 0, Math.round((customerCount ?? 0) * 0.6), totals.reserved, totals.deposited, totals.sold];
              const maxC = Math.max(...counts, 1);
              const pct = (counts[i] / maxC) * 100;
              return (
                <div key={stage.label} style={{ marginBottom: 14 }}>
                  <div className="flex-between" style={{ marginBottom: 5 }}>
                    <span style={{ fontSize: 13 }}>{stage.label}</span>
                    <span style={{ fontSize: 13, fontWeight: 700 }}>{counts[i]}</span>
                  </div>
                  <div style={{ height: 8, background: 'var(--surface)', borderRadius: 4, overflow: 'hidden' }}>
                    <div style={{ height: '100%', width: `${pct}%`, background: stage.color, borderRadius: 4, transition: 'width 0.8s ease' }} />
                  </div>
                </div>
              );
            })}
          </div>

          {/* Giỏ hàng Stats — REAL DATA */}
          <div className="card">
            <div className="flex-between mb-4">
              <h2 style={{ fontSize: 15, fontWeight: 700 }}>Giỏ hàng</h2>
              <a href="/gio-hang" style={{ fontSize: 12, color: 'var(--primary-light)' }}>Xem tất cả →</a>
            </div>
            {loadingStats ? (
              <div style={{ textAlign: 'center', color: 'var(--text-muted)', padding: '2rem 0' }}>
                Đang tải...
              </div>
            ) : (
              <>
                {[
                  { label: 'Còn hàng', count: totals.available, color: 'var(--status-available)' },
                  { label: 'Đặt chỗ', count: totals.reserved, color: 'var(--status-reserved)' },
                  { label: 'Đặt cọc', count: totals.deposited, color: 'var(--status-deposited)' },
                  { label: 'Đã bán', count: totals.sold, color: 'var(--status-sold)' },
                ].map(item => {
                  const pct = totals.total > 0 ? Math.round((item.count / totals.total) * 100) : 0;
                  return (
                    <div key={item.label} style={{ marginBottom: 14 }}>
                      <div className="flex-between" style={{ marginBottom: 5 }}>
                        <div style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
                          <div style={{ width: 10, height: 10, borderRadius: '50%', background: item.color }} />
                          <span style={{ fontSize: 13 }}>{item.label}</span>
                        </div>
                        <span style={{ fontSize: 13, fontWeight: 700 }}>
                          {item.count} <span style={{ color: 'var(--text-muted)', fontWeight: 400 }}>({pct}%)</span>
                        </span>
                      </div>
                      <div style={{ height: 6, background: 'var(--surface)', borderRadius: 4, overflow: 'hidden' }}>
                        <div style={{ height: '100%', width: `${pct}%`, background: item.color, borderRadius: 4 }} />
                      </div>
                    </div>
                  );
                })}
                <div style={{ borderTop: '1px solid var(--border)', paddingTop: 12, marginTop: 4, textAlign: 'center' }}>
                  <div style={{ fontSize: 11, color: 'var(--text-muted)' }}>TỔNG SỐ LÔ</div>
                  <div style={{ fontSize: 26, fontWeight: 800, color: 'var(--accent)' }}>{totals.total}</div>
                </div>
              </>
            )}
          </div>
        </div>

        {/* Phân khu Stats — REAL DATA */}
        {stats.length > 0 && (
          <div className="card">
            <div className="flex-between mb-4">
              <h2 style={{ fontSize: 15, fontWeight: 700 }}>Thống kê theo Phân khu</h2>
              <span style={{ fontSize: 12, color: 'var(--text-muted)' }}>Dữ liệu thực từ DB</span>
            </div>
            <div className="table-wrapper">
              <table>
                <thead>
                  <tr>
                    <th>Phân khu</th>
                    <th style={{ textAlign: 'center' }}>Tổng</th>
                    <th style={{ textAlign: 'center' }}>Available</th>
                    <th style={{ textAlign: 'center' }}>Đặt chỗ</th>
                    <th style={{ textAlign: 'center' }}>Đặt cọc</th>
                    <th style={{ textAlign: 'center' }}>Đã bán</th>
                    <th style={{ textAlign: 'right' }}>Doanh thu</th>
                  </tr>
                </thead>
                <tbody>
                  {stats.map(s => (
                    <tr key={s.subdivisionId}>
                      <td><span style={{ fontWeight: 700, color: 'var(--accent)' }}>{s.subdivisionName}</span></td>
                      <td style={{ textAlign: 'center' }}>{s.total}</td>
                      <td style={{ textAlign: 'center' }}><span className="badge badge-available">{s.available}</span></td>
                      <td style={{ textAlign: 'center' }}><span className="badge badge-reserved">{s.reserved}</span></td>
                      <td style={{ textAlign: 'center' }}><span className="badge badge-deposited">{s.deposited}</span></td>
                      <td style={{ textAlign: 'center' }}><span className="badge badge-sold">{s.sold}</span></td>
                      <td style={{ textAlign: 'right', fontWeight: 700 }}>{fmtRevenue(s.totalRevenue)}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        )}

        {/* If no data seeded yet */}
        {!loadingStats && stats.length === 0 && (
          <div className="card" style={{ textAlign: 'center', padding: '3rem', color: 'var(--text-muted)' }}>
            <div style={{ fontSize: 48, marginBottom: 12 }}>🏗️</div>
            <div style={{ fontWeight: 600, marginBottom: 8 }}>Chưa có dữ liệu giỏ hàng</div>
            <div style={{ fontSize: 13 }}>Hãy thêm dự án, phân khu và lô đất để bắt đầu.</div>
          </div>
        )}
      </div>
    </>
  );
}
