'use client';
import { useState, useEffect, useCallback } from 'react';
import { propertiesApi, transactionsApi, customersApi, commissionsApi } from '@/lib/api';

const API_URL = process.env.NEXT_PUBLIC_API_URL ?? 'http://localhost:8080';

async function downloadReport(type: 'excel' | 'pdf') {
  const token = localStorage.getItem('access_token');
  const res = await fetch(`${API_URL}/api/v1/reports/export/${type}`, {
    headers: { Authorization: `Bearer ${token}` },
  });
  if (!res.ok) { alert('Lỗi xuất báo cáo. Vui lòng thử lại.'); return; }
  const blob = await res.blob();
  const url  = URL.createObjectURL(blob);
  const a    = document.createElement('a');
  a.href = url;
  a.download = type === 'excel'
    ? `BaoCao_PhuongNam_${new Date().toISOString().slice(0,10)}.xlsx`
    : `BaoCao_PhuongNam_${new Date().toISOString().slice(0,10)}.pdf`;
  a.click();
  URL.revokeObjectURL(url);
}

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

function fmtMoney(v: number) {
  if (v >= 1_000_000_000) return `₫ ${(v / 1_000_000_000).toFixed(1)} tỷ`;
  if (v >= 1_000_000)     return `₫ ${(v / 1_000_000).toFixed(0)} tr`;
  return `₫ ${v.toLocaleString('vi-VN')}`;
}

// Mini bar chart component
function BarChart({ data, valueKey, labelKey, colorFn }: {
  data: Record<string, unknown>[];
  valueKey: string;
  labelKey: string;
  colorFn?: (i: number) => string;
}) {
  const values = data.map(d => Number(d[valueKey]));
  const max    = Math.max(...values, 1);
  const colors = ['#3b82f6', '#f59e0b', '#10b981', '#8b5cf6', '#ef4444', '#0ea5e9'];
  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 10 }}>
      {data.map((item, i) => {
        const pct = (Number(item[valueKey]) / max) * 100;
        const color = colorFn ? colorFn(i) : colors[i % colors.length];
        return (
          <div key={i}>
            <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: 5 }}>
              <span style={{ fontSize: 12 }}>{String(item[labelKey])}</span>
              <span style={{ fontSize: 12, fontWeight: 700 }}>{fmtMoney(Number(item[valueKey]))}</span>
            </div>
            <div style={{ height: 8, background: 'var(--surface)', borderRadius: 4, overflow: 'hidden' }}>
              <div style={{ height: '100%', width: `${pct}%`, background: color, borderRadius: 4, transition: 'width 1s ease' }} />
            </div>
          </div>
        );
      })}
    </div>
  );
}

// Donut chart (CSS-based)
function DonutChart({ segments }: { segments: { label: string; value: number; color: string }[] }) {
  const total = segments.reduce((s, i) => s + i.value, 0) || 1;
  let cumulative = 0;
  const size = 140;
  const r = 50;
  const cx = size / 2;
  const cy = size / 2;
  const circumference = 2 * Math.PI * r;

  return (
    <div style={{ display: 'flex', alignItems: 'center', gap: '1.5rem', flexWrap: 'wrap' }}>
      <svg width={size} height={size} style={{ flexShrink: 0 }}>
        {segments.map((seg, i) => {
          const pct    = seg.value / total;
          const offset = circumference * (1 - pct);
          const rotate = cumulative * 360;
          cumulative  += pct;
          return (
            <circle
              key={i}
              r={r} cx={cx} cy={cy}
              fill="none"
              stroke={seg.color}
              strokeWidth={18}
              strokeDasharray={`${circumference * pct} ${circumference * (1 - pct)}`}
              transform={`rotate(${rotate - 90} ${cx} ${cy})`}
              style={{ transition: 'stroke-dasharray 0.8s ease' }}
            />
          );
        })}
        <text x={cx} y={cy - 4}  textAnchor="middle" fill="var(--text-primary)" fontSize={14} fontWeight="800">{total}</text>
        <text x={cx} y={cy + 14} textAnchor="middle" fill="var(--text-muted)"   fontSize={9}>tổng lô</text>
      </svg>
      <div style={{ display: 'flex', flexDirection: 'column', gap: 8 }}>
        {segments.map(seg => (
          <div key={seg.label} style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
            <div style={{ width: 10, height: 10, borderRadius: 2, background: seg.color, flexShrink: 0 }} />
            <span style={{ fontSize: 12 }}>{seg.label}</span>
            <span style={{ fontSize: 12, fontWeight: 700, marginLeft: 4 }}>{seg.value}</span>
            <span style={{ fontSize: 11, color: 'var(--text-muted)' }}>({Math.round(seg.value / total * 100)}%)</span>
          </div>
        ))}
      </div>
    </div>
  );
}

export default function BaoCaoPage() {
  const [stats,       setStats]       = useState<PropertyStats[]>([]);
  const [txTotal,     setTxTotal]     = useState(0);
  const [custTotal,   setCustTotal]   = useState(0);
  const [commTotal,   setCommTotal]   = useState(0);
  const [commAmt,     setCommAmt]     = useState(0);
  const [loading,     setLoading]     = useState(true);
  const [period,      setPeriod]      = useState('all');

  const fetchAll = useCallback(async () => {
    setLoading(true);
    try {
      const [statsRes, txRes, custRes, commRes] = await Promise.all([
        propertiesApi.statistics(),
        transactionsApi.list({ pageSize: 1 }),
        customersApi.list({ pageSize: 1 }),
        commissionsApi.list({ pageSize: 100 }),
      ]);

      setStats(statsRes.data?.data ?? []);
      setTxTotal(txRes.data?.data?.totalCount ?? 0);
      setCustTotal(custRes.data?.data?.totalCount ?? 0);

      const commItems = commRes.data?.data?.items ?? [];
      setCommTotal(commItems.length);
      setCommAmt(commItems.reduce((s: number, c: { commissionAmount?: number }) => s + (c.commissionAmount ?? 0), 0));
    } catch (e) { console.error(e); }
    finally { setLoading(false); }
  }, []);

  useEffect(() => { fetchAll(); }, [fetchAll]);

  // Aggregates
  const totals = stats.reduce(
    (acc, s) => ({ total: acc.total + s.total, available: acc.available + s.available, reserved: acc.reserved + s.reserved, deposited: acc.deposited + s.deposited, sold: acc.sold + s.sold, revenue: acc.revenue + s.totalRevenue }),
    { total: 0, available: 0, reserved: 0, deposited: 0, sold: 0, revenue: 0 }
  );

  const conversionRate = totals.total > 0 ? ((totals.sold / totals.total) * 100).toFixed(1) : '0';
  const avgPrice       = totals.sold  > 0 ? totals.revenue / totals.sold : 0;

  const donutData = [
    { label: 'Còn hàng', value: totals.available, color: 'var(--status-available)' },
    { label: 'Đặt chỗ',  value: totals.reserved,  color: 'var(--status-reserved)'  },
    { label: 'Đặt cọc',  value: totals.deposited,  color: 'var(--status-deposited)' },
    { label: 'Đã bán',   value: totals.sold,        color: 'var(--status-sold)'      },
  ];

  const revenueBySubdivision = stats.map(s => ({
    subdivisionName: s.subdivisionName,
    totalRevenue:    s.totalRevenue,
  }));

  return (
    <>
      <div className="page-header">
        <div>
          <h1 style={{ fontSize: 18, fontWeight: 700 }}>📈 Báo cáo & Thống kê</h1>
          <p style={{ fontSize: 12, color: 'var(--text-muted)' }}>Dữ liệu thực từ cơ sở dữ liệu</p>
        </div>
        <div className="flex gap-2" style={{ flexWrap: 'wrap', alignItems: 'center' }}>
          {['week', 'month', 'quarter', 'all'].map(p => (
            <button key={p} onClick={() => setPeriod(p)}
              className={`btn btn-sm ${period === p ? 'btn-primary' : 'btn-ghost'}`}>
              {p === 'week' ? 'Tuần' : p === 'month' ? 'Tháng' : p === 'quarter' ? 'Quý' : 'Tất cả'}
            </button>
          ))}
          <div style={{ width: 1, height: 24, background: 'var(--border-color)', margin: '0 4px' }} />
          <button
            id="btn-export-excel"
            onClick={() => downloadReport('excel')}
            style={{ display: 'flex', alignItems: 'center', gap: 5, padding: '6px 14px', borderRadius: 8, border: '1px solid #10b981', background: '#10b98115', color: '#10b981', cursor: 'pointer', fontSize: 12, fontWeight: 600 }}
          >
            📊 Excel
          </button>
          <button
            id="btn-export-pdf"
            onClick={() => downloadReport('pdf')}
            style={{ display: 'flex', alignItems: 'center', gap: 5, padding: '6px 14px', borderRadius: 8, border: '1px solid #ef4444', background: '#ef444415', color: '#ef4444', cursor: 'pointer', fontSize: 12, fontWeight: 600 }}
          >
            📄 PDF
          </button>
        </div>
      </div>

      <div className="page-body">
        {loading ? (
          <div style={{ textAlign: 'center', padding: '5rem', color: 'var(--text-muted)' }}>Đang tải dữ liệu...</div>
        ) : (
          <>
            {/* KPI Row */}
            <div style={{ display: 'grid', gridTemplateColumns: 'repeat(4, 1fr)', gap: '1rem', marginBottom: '1.5rem' }}>
              {[
                { label: 'Tổng doanh thu',   value: fmtMoney(totals.revenue), sub: 'từ lô đã bán', color: '#3b82f6', icon: '💰' },
                { label: 'Tỷ lệ hấp thụ',   value: `${conversionRate}%`,     sub: `${totals.sold}/${totals.total} lô`, color: '#10b981', icon: '📊' },
                { label: 'Giá trung bình',   value: fmtMoney(avgPrice),       sub: 'mỗi lô đã bán', color: '#f59e0b', icon: '🏷️' },
                { label: 'Hoa hồng tổng',   value: fmtMoney(commAmt),        sub: `${commTotal} giao dịch`, color: '#8b5cf6', icon: '💸' },
              ].map(k => (
                <div key={k.label} style={{ background: 'var(--bg-secondary)', border: '1px solid var(--border-color)', borderRadius: 14, padding: '1.25rem', position: 'relative', overflow: 'hidden' }}>
                  <div style={{ position: 'absolute', top: 12, right: 14, fontSize: 28, opacity: 0.15 }}>{k.icon}</div>
                  <div style={{ fontSize: 11, color: 'var(--text-muted)', marginBottom: 8, textTransform: 'uppercase', letterSpacing: '0.06em' }}>{k.label}</div>
                  <div style={{ fontSize: '1.4rem', fontWeight: 800, color: k.color, marginBottom: 4 }}>{k.value}</div>
                  <div style={{ fontSize: 11, color: 'var(--text-muted)' }}>{k.sub}</div>
                  <div style={{ height: 3, background: k.color, borderRadius: 2, marginTop: 12, opacity: 0.4 }} />
                </div>
              ))}
            </div>

            <div className="grid-2 mb-4">
              {/* Donut — Giỏ hàng */}
              <div className="card">
                <h2 style={{ fontWeight: 700, fontSize: 14, marginBottom: '1.25rem' }}>🏘️ Tình trạng Giỏ hàng</h2>
                <DonutChart segments={donutData} />
              </div>

              {/* Bar — Revenue by subdivision */}
              <div className="card">
                <h2 style={{ fontWeight: 700, fontSize: 14, marginBottom: '1.25rem' }}>💰 Doanh thu theo Phân khu</h2>
                {revenueBySubdivision.every(s => s.totalRevenue === 0) ? (
                  <div style={{ textAlign: 'center', color: 'var(--text-muted)', padding: '2rem', fontSize: 13 }}>
                    Chưa có giao dịch hoàn tất. Tạo giao dịch và duyệt để xem doanh thu.
                  </div>
                ) : (
                  <BarChart data={revenueBySubdivision} valueKey="totalRevenue" labelKey="subdivisionName" />
                )}
              </div>
            </div>

            {/* Subdivision detail table */}
            <div className="card" style={{ padding: 0 }}>
              <div style={{ padding: '1rem 1.25rem', borderBottom: '1px solid var(--border-color)' }}>
                <h2 style={{ fontWeight: 700, fontSize: 14 }}>📋 Chi tiết theo Phân khu</h2>
              </div>
              <div className="table-wrapper">
                <table>
                  <thead>
                    <tr>
                      <th>Phân khu</th>
                      <th style={{ textAlign: 'center' }}>Tổng lô</th>
                      <th style={{ textAlign: 'center' }}>Còn hàng</th>
                      <th style={{ textAlign: 'center' }}>Đặt chỗ</th>
                      <th style={{ textAlign: 'center' }}>Đặt cọc</th>
                      <th style={{ textAlign: 'center' }}>Đã bán</th>
                      <th style={{ textAlign: 'center' }}>Hấp thụ</th>
                      <th style={{ textAlign: 'right' }}>Doanh thu</th>
                    </tr>
                  </thead>
                  <tbody>
                    {stats.map(s => {
                      const abs = s.total > 0 ? Math.round((s.sold / s.total) * 100) : 0;
                      return (
                        <tr key={s.subdivisionId}>
                          <td>
                            <div style={{ fontWeight: 700, color: 'var(--accent-blue)' }}>{s.subdivisionName}</div>
                          </td>
                          <td style={{ textAlign: 'center', fontWeight: 700 }}>{s.total}</td>
                          <td style={{ textAlign: 'center' }}><span className="badge badge-available">{s.available}</span></td>
                          <td style={{ textAlign: 'center' }}><span className="badge badge-reserved">{s.reserved}</span></td>
                          <td style={{ textAlign: 'center' }}><span className="badge badge-deposited">{s.deposited}</span></td>
                          <td style={{ textAlign: 'center' }}><span className="badge badge-sold">{s.sold}</span></td>
                          <td style={{ textAlign: 'center' }}>
                            <div style={{ display: 'flex', alignItems: 'center', gap: 6, justifyContent: 'center' }}>
                              <div style={{ height: 5, width: 60, background: 'var(--surface)', borderRadius: 3, overflow: 'hidden' }}>
                                <div style={{ height: '100%', width: `${abs}%`, background: 'var(--status-sold)', borderRadius: 3 }} />
                              </div>
                              <span style={{ fontSize: 12, fontWeight: 600 }}>{abs}%</span>
                            </div>
                          </td>
                          <td style={{ textAlign: 'right', fontWeight: 700, color: 'hsl(145 63% 42%)' }}>
                            {s.totalRevenue > 0 ? fmtMoney(s.totalRevenue) : <span style={{ color: 'var(--text-muted)', fontWeight: 400 }}>—</span>}
                          </td>
                        </tr>
                      );
                    })}
                    {/* Total row */}
                    <tr style={{ background: 'var(--bg-tertiary)', fontWeight: 700 }}>
                      <td>TỔNG</td>
                      <td style={{ textAlign: 'center' }}>{totals.total}</td>
                      <td style={{ textAlign: 'center' }}>{totals.available}</td>
                      <td style={{ textAlign: 'center' }}>{totals.reserved}</td>
                      <td style={{ textAlign: 'center' }}>{totals.deposited}</td>
                      <td style={{ textAlign: 'center' }}>{totals.sold}</td>
                      <td style={{ textAlign: 'center' }}>{conversionRate}%</td>
                      <td style={{ textAlign: 'right', color: 'hsl(145 63% 42%)' }}>{fmtMoney(totals.revenue)}</td>
                    </tr>
                  </tbody>
                </table>
              </div>
            </div>

            {/* Summary cards */}
            <div className="grid-4" style={{ marginTop: '1rem' }}>
              {[
                { label: 'Tổng giao dịch', value: String(txTotal), icon: '📝', color: 'var(--accent-blue)' },
                { label: 'Tổng khách hàng', value: String(custTotal), icon: '👥', color: '#f59e0b' },
                { label: 'Lô chưa bán', value: String(totals.available + totals.reserved + totals.deposited), icon: '🏘️', color: '#10b981' },
                { label: 'GV tiềm năng', value: fmtMoney((totals.available + totals.reserved + totals.deposited) * avgPrice), icon: '🎯', color: '#8b5cf6' },
              ].map(s => (
                <div key={s.label} style={{ background: 'var(--bg-secondary)', border: '1px solid var(--border-color)', borderRadius: 12, padding: '1rem', display: 'flex', gap: '0.75rem', alignItems: 'center' }}>
                  <div style={{ fontSize: 28 }}>{s.icon}</div>
                  <div>
                    <div style={{ fontSize: '1.1rem', fontWeight: 800, color: s.color }}>{s.value}</div>
                    <div style={{ fontSize: 11, color: 'var(--text-muted)' }}>{s.label}</div>
                  </div>
                </div>
              ))}
            </div>
          </>
        )}
      </div>
    </>
  );
}
