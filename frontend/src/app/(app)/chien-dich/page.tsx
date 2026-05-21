'use client';
import { useState } from 'react';
import { transactionsApi } from '@/lib/api';

// Mock marketing data — campaigns sẽ có API riêng khi có thời gian
const MOCK_CAMPAIGNS = [
  { id: 1, name: 'Ra mắt London Phase 2', channel: 'Facebook Ads', budget: 50_000_000, spent: 38_200_000, leads: 47, status: 'active', start: '01/05/2026', end: '31/05/2026' },
  { id: 2, name: 'Open House Geneva',      channel: 'Zalo OA',      budget: 20_000_000, spent: 15_800_000, leads: 23, status: 'active', start: '10/05/2026', end: '25/05/2026' },
  { id: 3, name: 'Email Blast Paris Q2',   channel: 'Email',         budget: 5_000_000,  spent: 5_000_000,  leads: 12, status: 'done',   start: '01/04/2026', end: '30/04/2026' },
  { id: 4, name: 'Referral Chương trình',  channel: 'Giới thiệu',   budget: 0,           spent: 0,          leads: 18, status: 'active', start: '01/01/2026', end: '31/12/2026' },
  { id: 5, name: 'Google Search Ads',      channel: 'Google Ads',   budget: 30_000_000, spent: 12_400_000, leads: 9,  status: 'active', start: '15/05/2026', end: '15/06/2026' },
];

const LEAD_SOURCES = [
  { name: 'Facebook Ads', count: 47, pct: 36, color: '#1877f2' },
  { name: 'Zalo OA',      count: 23, pct: 18, color: '#00b14f' },
  { name: 'Giới thiệu',   count: 18, pct: 14, color: '#f59e0b' },
  { name: 'Email',        count: 12, pct:  9, color: '#6366f1' },
  { name: 'Google Ads',   count:  9, pct:  7, color: '#ea4335' },
  { name: 'Landing Page', count: 21, pct: 16, color: '#0ea5e9' },
];

function fmtMoney(v: number) {
  if (v >= 1_000_000) return `₫ ${(v / 1_000_000).toFixed(1)} tr`;
  return `₫ ${v.toLocaleString('vi-VN')}`;
}

export default function ChienDichPage() {
  const [showCreate, setShowCreate] = useState(false);

  const totalBudget = MOCK_CAMPAIGNS.reduce((s, c) => s + c.budget, 0);
  const totalSpent  = MOCK_CAMPAIGNS.reduce((s, c) => s + c.spent,  0);
  const totalLeads  = MOCK_CAMPAIGNS.reduce((s, c) => s + c.leads,  0);
  const activeCnt   = MOCK_CAMPAIGNS.filter(c => c.status === 'active').length;

  return (
    <>
      <div className="page-header">
        <div>
          <h1 style={{ fontSize: 18, fontWeight: 700 }}>📢 Chiến dịch Marketing</h1>
          <p style={{ fontSize: 12, color: 'var(--text-muted)' }}>
            {activeCnt} chiến dịch đang chạy — {totalLeads} leads tổng
          </p>
        </div>
        <button className="btn btn-accent btn-sm" onClick={() => setShowCreate(true)}>+ Tạo chiến dịch</button>
      </div>

      <div className="page-body">
        {/* Stats */}
        <div className="grid-4 mb-4">
          {[
            { label: 'Tổng ngân sách', value: fmtMoney(totalBudget), color: 'blue',   icon: '💳' },
            { label: 'Đã chi',         value: fmtMoney(totalSpent),  color: 'gold',   icon: '💸' },
            { label: 'Leads thu được', value: String(totalLeads),    color: 'green',  icon: '🎯' },
            { label: 'Đang chạy',      value: String(activeCnt),     color: 'purple', icon: '🚀' },
          ].map(s => (
            <div key={s.label} className={`stat-card ${s.color}`}>
              <div style={{ fontSize: 24 }}>{s.icon}</div>
              <div className="stat-value" style={{ fontSize: s.value.includes('₫') ? '1.1rem' : undefined }}>{s.value}</div>
              <div className="stat-label">{s.label}</div>
            </div>
          ))}
        </div>

        <div className="grid-2 mb-4" style={{ gridTemplateColumns: '1.6fr 1fr' }}>
          {/* Campaign list */}
          <div className="card" style={{ padding: 0 }}>
            <div style={{ padding: '1rem 1.25rem', borderBottom: '1px solid var(--border-color)' }}>
              <h2 style={{ fontWeight: 700, fontSize: 14 }}>Danh sách chiến dịch</h2>
            </div>
            <div className="table-wrapper">
              <table>
                <thead>
                  <tr>
                    <th>Chiến dịch</th>
                    <th>Kênh</th>
                    <th style={{ textAlign: 'right' }}>Ngân sách</th>
                    <th style={{ textAlign: 'right' }}>Leads</th>
                    <th>Thời gian</th>
                    <th>Trạng thái</th>
                  </tr>
                </thead>
                <tbody>
                  {MOCK_CAMPAIGNS.map(c => (
                    <tr key={c.id}>
                      <td style={{ fontWeight: 600 }}>{c.name}</td>
                      <td style={{ fontSize: 12, color: 'var(--text-secondary)' }}>{c.channel}</td>
                      <td style={{ textAlign: 'right' }}>
                        <div style={{ fontWeight: 600, fontSize: 13 }}>{c.budget > 0 ? fmtMoney(c.budget) : '—'}</div>
                        {c.budget > 0 && (
                          <div style={{ fontSize: 10, color: 'var(--text-muted)' }}>
                            Đã chi: {fmtMoney(c.spent)} ({Math.round(c.spent / c.budget * 100)}%)
                          </div>
                        )}
                      </td>
                      <td style={{ textAlign: 'right', fontWeight: 700, color: 'var(--accent-blue)' }}>{c.leads}</td>
                      <td style={{ fontSize: 11, color: 'var(--text-muted)' }}>{c.start} → {c.end}</td>
                      <td>
                        <span className={`badge ${c.status === 'active' ? 'badge-available' : 'badge-locked'}`}>
                          {c.status === 'active' ? '🟢 Đang chạy' : '⚫ Kết thúc'}
                        </span>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>

          {/* Lead source chart */}
          <div className="card">
            <h2 style={{ fontWeight: 700, fontSize: 14, marginBottom: '1rem' }}>📊 Nguồn Leads</h2>
            {LEAD_SOURCES.map(s => (
              <div key={s.name} style={{ marginBottom: 12 }}>
                <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: 5 }}>
                  <div style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
                    <div style={{ width: 10, height: 10, borderRadius: 2, background: s.color }} />
                    <span style={{ fontSize: 13 }}>{s.name}</span>
                  </div>
                  <span style={{ fontSize: 13, fontWeight: 700 }}>{s.count} <span style={{ color: 'var(--text-muted)', fontWeight: 400 }}>({s.pct}%)</span></span>
                </div>
                <div style={{ height: 6, background: 'var(--surface)', borderRadius: 4, overflow: 'hidden' }}>
                  <div style={{ height: '100%', width: `${s.pct}%`, background: s.color, borderRadius: 4, transition: 'width 0.8s ease' }} />
                </div>
              </div>
            ))}
            <div style={{ marginTop: '1rem', padding: '0.75rem', background: 'var(--bg-tertiary)', borderRadius: 8, fontSize: 12, color: 'var(--text-muted)', textAlign: 'center' }}>
              💡 Chi phí trung bình / lead: <b style={{ color: 'var(--text-primary)' }}>{fmtMoney(Math.round(totalSpent / totalLeads))}</b>
            </div>
          </div>
        </div>
      </div>

      {/* Create modal placeholder */}
      {showCreate && (
        <div className="modal-overlay" onClick={() => setShowCreate(false)}>
          <div className="modal" onClick={e => e.stopPropagation()} style={{ maxWidth: 480 }}>
            <div className="modal-header">
              <h2 style={{ fontSize: 16, fontWeight: 700 }}>📢 Tạo Chiến dịch mới</h2>
              <button className="modal-close" onClick={() => setShowCreate(false)}>✕</button>
            </div>
            <div style={{ color: 'var(--text-muted)', fontSize: 13, padding: '1rem 0' }}>
              Tính năng đang phát triển. Dữ liệu chiến dịch sẽ được kết nối API trong phiên tiếp theo.
            </div>
            <div style={{ textAlign: 'right' }}>
              <button className="btn btn-ghost" onClick={() => setShowCreate(false)}>Đóng</button>
            </div>
          </div>
        </div>
      )}
    </>
  );
}
