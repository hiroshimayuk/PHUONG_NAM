'use client';
import { useState, useEffect, useCallback } from 'react';
import { campaignsApi } from '@/lib/api';

// ── Types ─────────────────────────────────────────────────────────────────────
interface Campaign {
  campaignId: number;
  name: string;
  description?: string;
  channel: string;
  budget: number;
  spent: number;
  leadCount: number;
  status: string;
  startDate: string;
  endDate?: string;
  createdByName: string;
  createdAt: string;
}

interface ChannelStat {
  channel: string;
  leadCount: number;
  campaignCount: number;
  totalSpent: number;
}

interface CampaignStats {
  totalCampaigns: number;
  activeCampaigns: number;
  totalBudget: number;
  totalSpent: number;
  totalLeads: number;
  byChannel: ChannelStat[];
}

// ── Helpers ───────────────────────────────────────────────────────────────────
function fmtMoney(v: number) {
  if (v >= 1_000_000_000) return `₫ ${(v / 1_000_000_000).toFixed(1)} tỷ`;
  if (v >= 1_000_000) return `₫ ${(v / 1_000_000).toFixed(1)} tr`;
  return `₫ ${v.toLocaleString('vi-VN')}`;
}

function fmtDate(d?: string) {
  if (!d) return '—';
  const dt = new Date(d);
  return `${String(dt.getDate()).padStart(2, '0')}/${String(dt.getMonth() + 1).padStart(2, '0')}/${dt.getFullYear()}`;
}

const CHANNEL_COLORS: Record<string, string> = {
  'Facebook Ads': '#1877f2',
  'Zalo OA': '#00b14f',
  'Email': '#6366f1',
  'Google Ads': '#ea4335',
  'Giới thiệu': '#f59e0b',
  'Landing Page': '#0ea5e9',
  'TikTok Ads': '#fe2c55',
};

const CHANNELS = ['Facebook Ads', 'Zalo OA', 'Email', 'Google Ads', 'Giới thiệu', 'Landing Page', 'TikTok Ads'];

function getChannelColor(channel: string) {
  return CHANNEL_COLORS[channel] ?? '#8b5cf6';
}

function statusBadge(status: string) {
  const map: Record<string, { cls: string; label: string }> = {
    Active:  { cls: 'badge-available', label: '🟢 Đang chạy' },
    Paused:  { cls: 'badge-reserved',  label: '🟡 Tạm dừng' },
    Ended:   { cls: 'badge-locked',    label: '⚫ Kết thúc' },
    Draft:   { cls: 'badge-deposited', label: '🔵 Nháp' },
  };
  const s = map[status] ?? { cls: 'badge-locked', label: status };
  return <span className={`badge ${s.cls}`}>{s.label}</span>;
}

// ── Create Modal ──────────────────────────────────────────────────────────────
function CreateModal({ onClose, onCreated }: { onClose: () => void; onCreated: () => void }) {
  const [form, setForm] = useState({
    name: '', description: '', channel: 'Facebook Ads',
    budget: '', startDate: '', endDate: '',
  });
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    if (!form.name.trim() || !form.startDate) { setError('Vui lòng nhập tên và ngày bắt đầu.'); return; }
    setSaving(true);
    try {
      await campaignsApi.create({
        name: form.name.trim(),
        description: form.description.trim() || undefined,
        channel: form.channel,
        budget: parseFloat(form.budget) || 0,
        startDate: form.startDate,
        endDate: form.endDate || undefined,
      });
      onCreated();
      onClose();
    } catch {
      setError('Tạo chiến dịch thất bại. Vui lòng thử lại.');
    } finally {
      setSaving(false);
    }
  }

  return (
    <div className="modal-backdrop" onClick={onClose}>
      <div className="modal" onClick={e => e.stopPropagation()} style={{ maxWidth: 520 }}>
        <div className="modal-header">
          <h2 style={{ fontSize: 16, fontWeight: 700 }}>📢 Tạo Chiến dịch mới</h2>
          <button className="modal-close" onClick={onClose}>✕</button>
        </div>
        <form onSubmit={handleSubmit} style={{ padding: '1rem 0 0' }}>
          {error && <div style={{ color: 'var(--accent-red)', fontSize: 13, marginBottom: 12 }}>{error}</div>}
          <div className="form-group">
            <label className="form-label">Tên chiến dịch *</label>
            <input className="form-control" value={form.name} onChange={e => setForm(f => ({ ...f, name: e.target.value }))} placeholder="VD: Ra mắt London Phase 3" />
          </div>
          <div className="form-group">
            <label className="form-label">Mô tả</label>
            <input className="form-control" value={form.description} onChange={e => setForm(f => ({ ...f, description: e.target.value }))} placeholder="Mô tả ngắn về chiến dịch" />
          </div>
          <div className="form-group">
            <label className="form-label">Kênh marketing *</label>
            <select className="form-control" value={form.channel} onChange={e => setForm(f => ({ ...f, channel: e.target.value }))}>
              {CHANNELS.map(c => <option key={c} value={c}>{c}</option>)}
            </select>
          </div>
          <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr 1fr', gap: 12 }}>
            <div className="form-group">
              <label className="form-label">Ngân sách (₫)</label>
              <input className="form-control" type="number" value={form.budget} onChange={e => setForm(f => ({ ...f, budget: e.target.value }))} placeholder="0" min="0" />
            </div>
            <div className="form-group">
              <label className="form-label">Ngày bắt đầu *</label>
              <input className="form-control" type="date" value={form.startDate} onChange={e => setForm(f => ({ ...f, startDate: e.target.value }))} />
            </div>
            <div className="form-group">
              <label className="form-label">Ngày kết thúc</label>
              <input className="form-control" type="date" value={form.endDate} onChange={e => setForm(f => ({ ...f, endDate: e.target.value }))} />
            </div>
          </div>
          <div style={{ display: 'flex', justifyContent: 'flex-end', gap: 8, marginTop: 12 }}>
            <button type="button" className="btn btn-ghost" onClick={onClose}>Hủy</button>
            <button type="submit" className="btn btn-accent" disabled={saving}>
              {saving ? 'Đang tạo...' : 'Tạo chiến dịch'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}

// ── Main Page ─────────────────────────────────────────────────────────────────
export default function ChienDichPage() {
  const [campaigns, setCampaigns] = useState<Campaign[]>([]);
  const [stats, setStats] = useState<CampaignStats | null>(null);
  const [loading, setLoading] = useState(true);
  const [showCreate, setShowCreate] = useState(false);
  const [filterStatus, setFilterStatus] = useState('');
  const [filterChannel, setFilterChannel] = useState('');
  const [search, setSearch] = useState('');

  const load = useCallback(async () => {
    setLoading(true);
    try {
      const params: Record<string, unknown> = {};
      if (filterStatus) params.status = filterStatus;
      if (filterChannel) params.channel = filterChannel;
      if (search) params.search = search;

      const [listRes, statsRes] = await Promise.all([
        campaignsApi.list(params),
        campaignsApi.stats(),
      ]);
      const listData = (listRes.data as { data: { items: Campaign[] } }).data;
      const statsData = (statsRes.data as { data: CampaignStats }).data;
      setCampaigns(listData.items ?? []);
      setStats(statsData);
    } catch {
      console.error('Failed to load campaigns');
    } finally {
      setLoading(false);
    }
  }, [filterStatus, filterChannel, search]);

  useEffect(() => { load(); }, [load]);

  const maxLeads = Math.max(...(stats?.byChannel.map(c => c.leadCount) ?? [1]), 1);

  return (
    <>
      <div className="page-header">
        <div>
          <h1 style={{ fontSize: 18, fontWeight: 700 }}>📢 Chiến dịch Marketing</h1>
          <p style={{ fontSize: 12, color: 'var(--text-muted)' }}>
            {stats ? `${stats.activeCampaigns} đang chạy — ${stats.totalLeads} leads tổng` : 'Đang tải...'}
          </p>
        </div>
        <button className="btn btn-accent btn-sm" onClick={() => setShowCreate(true)}>+ Tạo chiến dịch</button>
      </div>

      <div className="page-body">
        {/* Stats */}
        <div className="grid-4 mb-4">
          {[
            { label: 'Tổng ngân sách', value: fmtMoney(stats?.totalBudget ?? 0), color: 'blue',   icon: '💳' },
            { label: 'Đã chi',         value: fmtMoney(stats?.totalSpent ?? 0),  color: 'gold',   icon: '💸' },
            { label: 'Leads thu được', value: String(stats?.totalLeads ?? 0),    color: 'green',  icon: '🎯' },
            { label: 'Đang chạy',      value: String(stats?.activeCampaigns ?? 0), color: 'purple', icon: '🚀' },
          ].map(s => (
            <div key={s.label} className={`stat-card ${s.color}`}>
              <div style={{ fontSize: 24 }}>{s.icon}</div>
              <div className="stat-value" style={{ fontSize: s.value.includes('₫') ? '1.1rem' : undefined }}>{s.value}</div>
              <div className="stat-label">{s.label}</div>
            </div>
          ))}
        </div>

        {/* Filter bar */}
        <div className="card mb-4" style={{ padding: '0.75rem 1rem' }}>
          <div style={{ display: 'flex', gap: 12, flexWrap: 'wrap', alignItems: 'center' }}>
            <input
              className="form-control"
              placeholder="🔍 Tìm chiến dịch..."
              value={search}
              onChange={e => setSearch(e.target.value)}
              style={{ maxWidth: 220 }}
            />
            <select className="form-control" value={filterStatus} onChange={e => setFilterStatus(e.target.value)} style={{ maxWidth: 160 }}>
              <option value="">Tất cả trạng thái</option>
              <option value="Active">Đang chạy</option>
              <option value="Paused">Tạm dừng</option>
              <option value="Ended">Kết thúc</option>
              <option value="Draft">Nháp</option>
            </select>
            <select className="form-control" value={filterChannel} onChange={e => setFilterChannel(e.target.value)} style={{ maxWidth: 180 }}>
              <option value="">Tất cả kênh</option>
              {CHANNELS.map(c => <option key={c} value={c}>{c}</option>)}
            </select>
            {(filterStatus || filterChannel || search) && (
              <button className="btn btn-ghost btn-sm" onClick={() => { setFilterStatus(''); setFilterChannel(''); setSearch(''); }}>
                Xóa bộ lọc
              </button>
            )}
          </div>
        </div>

        <div className="grid-2 mb-4" style={{ gridTemplateColumns: '1.6fr 1fr' }}>
          {/* Campaign list */}
          <div className="card" style={{ padding: 0 }}>
            <div style={{ padding: '1rem 1.25rem', borderBottom: '1px solid var(--border-color)', display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
              <h2 style={{ fontWeight: 700, fontSize: 14 }}>Danh sách chiến dịch</h2>
              <span style={{ fontSize: 12, color: 'var(--text-muted)' }}>{campaigns.length} chiến dịch</span>
            </div>
            {loading ? (
              <div style={{ padding: '2rem', textAlign: 'center', color: 'var(--text-muted)' }}>⏳ Đang tải...</div>
            ) : campaigns.length === 0 ? (
              <div style={{ padding: '2rem', textAlign: 'center', color: 'var(--text-muted)' }}>
                Chưa có chiến dịch nào. <button className="btn btn-ghost btn-sm" onClick={() => setShowCreate(true)}>Tạo ngay</button>
              </div>
            ) : (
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
                    {campaigns.map(c => (
                      <tr key={c.campaignId}>
                        <td>
                          <div style={{ fontWeight: 600 }}>{c.name}</div>
                          {c.description && <div style={{ fontSize: 11, color: 'var(--text-muted)' }}>{c.description}</div>}
                        </td>
                        <td>
                          <span style={{ display: 'flex', alignItems: 'center', gap: 6 }}>
                            <span style={{ width: 8, height: 8, borderRadius: '50%', background: getChannelColor(c.channel), flexShrink: 0 }} />
                            <span style={{ fontSize: 12, color: 'var(--text-secondary)' }}>{c.channel}</span>
                          </span>
                        </td>
                        <td style={{ textAlign: 'right' }}>
                          <div style={{ fontWeight: 600, fontSize: 13 }}>{c.budget > 0 ? fmtMoney(c.budget) : '—'}</div>
                          {c.budget > 0 && (
                            <div style={{ fontSize: 10, color: 'var(--text-muted)' }}>
                              Chi: {fmtMoney(c.spent)} ({Math.round(c.spent / c.budget * 100)}%)
                            </div>
                          )}
                        </td>
                        <td style={{ textAlign: 'right', fontWeight: 700, color: 'var(--accent-blue)' }}>{c.leadCount}</td>
                        <td style={{ fontSize: 11, color: 'var(--text-muted)' }}>
                          {fmtDate(c.startDate)} → {fmtDate(c.endDate)}
                        </td>
                        <td>{statusBadge(c.status)}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            )}
          </div>

          {/* Channel chart */}
          <div className="card">
            <h2 style={{ fontWeight: 700, fontSize: 14, marginBottom: '1rem' }}>📊 Nguồn Leads theo kênh</h2>
            {!stats || stats.byChannel.length === 0 ? (
              <div style={{ color: 'var(--text-muted)', fontSize: 13, textAlign: 'center', padding: '2rem 0' }}>
                Chưa có dữ liệu leads.
              </div>
            ) : (
              <>
                {stats.byChannel.map(s => (
                  <div key={s.channel} style={{ marginBottom: 14 }}>
                    <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: 5 }}>
                      <div style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
                        <div style={{ width: 10, height: 10, borderRadius: 2, background: getChannelColor(s.channel) }} />
                        <span style={{ fontSize: 13 }}>{s.channel}</span>
                      </div>
                      <span style={{ fontSize: 13, fontWeight: 700 }}>
                        {s.leadCount} <span style={{ color: 'var(--text-muted)', fontWeight: 400 }}>
                          ({maxLeads > 0 ? Math.round(s.leadCount / stats.totalLeads * 100) : 0}%)
                        </span>
                      </span>
                    </div>
                    <div style={{ height: 6, background: 'var(--surface)', borderRadius: 4, overflow: 'hidden' }}>
                      <div style={{
                        height: '100%',
                        width: `${maxLeads > 0 ? (s.leadCount / maxLeads * 100) : 0}%`,
                        background: getChannelColor(s.channel),
                        borderRadius: 4,
                        transition: 'width 0.8s ease'
                      }} />
                    </div>
                    <div style={{ fontSize: 11, color: 'var(--text-muted)', marginTop: 3 }}>
                      {s.campaignCount} chiến dịch · Chi: {fmtMoney(s.totalSpent)}
                    </div>
                  </div>
                ))}
                {stats.totalLeads > 0 && stats.totalSpent > 0 && (
                  <div style={{ marginTop: '1rem', padding: '0.75rem', background: 'var(--bg-tertiary)', borderRadius: 8, fontSize: 12, color: 'var(--text-muted)', textAlign: 'center' }}>
                    💡 Chi phí trung bình / lead:{' '}
                    <b style={{ color: 'var(--text-primary)' }}>{fmtMoney(Math.round(stats.totalSpent / stats.totalLeads))}</b>
                  </div>
                )}
              </>
            )}
          </div>
        </div>
      </div>

      {showCreate && (
        <CreateModal
          onClose={() => setShowCreate(false)}
          onCreated={load}
        />
      )}
    </>
  );
}
