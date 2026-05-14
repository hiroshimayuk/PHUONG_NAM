'use client';
import { useState, useMemo } from 'react';

// Mock inventory data (Ecocity Premia style)
const MOCK_PROPERTIES = [
  // London
  { id: 1, code: 'GV3.1.2', commercialCode: 'L12', subdivision: 'London', type: 'Biệt Thự', area: 185.5, floor: 320, frontage: 8.5, dir: 'Đông Nam', price: 8500000000, rumorMin: 8000000000, rumorMax: 9000000000, status: 'available', construction: 'Đang thi công', legal: 'Đã có sổ' },
  { id: 2, code: 'GV3.1.5', commercialCode: 'L15', subdivision: 'London', type: 'Biệt Thự', area: 192.0, floor: 340, frontage: 9.0, dir: 'Tây Nam', price: 9100000000, rumorMin: 8500000000, rumorMax: 9500000000, status: 'reserved', construction: 'Đang thi công', legal: 'Đã có sổ' },
  { id: 3, code: 'LK5.2.3', commercialCode: 'L23', subdivision: 'London', type: 'Nhà Phố', area: 90.0, floor: 200, frontage: 5.0, dir: 'Đông', price: 4200000000, rumorMin: 4000000000, rumorMax: 4500000000, status: 'deposited', construction: 'Đã cất nóc', legal: 'Đã có sổ' },
  { id: 4, code: 'LK5.3.1', commercialCode: 'L31', subdivision: 'London', type: 'Nhà Phố', area: 88.0, floor: 196, frontage: 5.0, dir: 'Tây', price: 4100000000, rumorMin: null, rumorMax: null, status: 'sold', construction: 'Hoàn thiện', legal: 'Đã có sổ' },
  { id: 5, code: 'GV4.2.1', commercialCode: 'L41', subdivision: 'London', type: 'Biệt Thự', area: 210.0, floor: 380, frontage: 10.0, dir: 'Bắc', price: 10500000000, rumorMin: 10000000000, rumorMax: 11000000000, status: 'available', construction: 'Chưa thi công', legal: 'Chờ pháp lý' },
  // Paris
  { id: 6, code: 'PAR.2.1', commercialCode: 'P01', subdivision: 'Paris', type: 'Biệt Thự', area: 220.0, floor: 400, frontage: 11.0, dir: 'Đông Nam', price: 11200000000, rumorMin: 10800000000, rumorMax: 11800000000, status: 'available', construction: 'Chưa thi công', legal: 'Chờ pháp lý' },
  { id: 7, code: 'PAR.3.2', commercialCode: 'P08', subdivision: 'Paris', type: 'Nhà Phố', area: 95.0, floor: 210, frontage: 5.5, dir: 'Tây Nam', price: 4800000000, rumorMin: 4500000000, rumorMax: 5100000000, status: 'reserved', construction: 'Đang thi công', legal: 'Đã có sổ' },
  { id: 8, code: 'PAR.4.5', commercialCode: 'P45', subdivision: 'Paris', type: 'Nhà Phố', area: 92.0, floor: 205, frontage: 5.2, dir: 'Đông', price: 4600000000, rumorMin: 4300000000, rumorMax: 4900000000, status: 'sold', construction: 'Hoàn thiện', legal: 'Đã có sổ' },
  // Geneva
  { id: 9, code: 'GNV.1.1', commercialCode: 'G01', subdivision: 'Geneva', type: 'Biệt Thự', area: 250.0, floor: 450, frontage: 12.0, dir: 'Nam', price: 13500000000, rumorMin: 13000000000, rumorMax: 14500000000, status: 'available', construction: 'Chưa thi công', legal: 'Chờ pháp lý' },
  { id: 10, code: 'GNV.2.3', commercialCode: 'G23', subdivision: 'Geneva', type: 'Biệt Thự', area: 235.0, floor: 420, frontage: 11.5, dir: 'Đông', price: 12200000000, rumorMin: 11800000000, rumorMax: 12800000000, status: 'deposited', construction: 'Đang thi công', legal: 'Đã có sổ' },
];

const STATUS_OPTIONS = [
  { value: '', label: 'Tất cả trạng thái' },
  { value: 'available', label: '🟢 Còn hàng' },
  { value: 'reserved', label: '🟡 Đặt chỗ' },
  { value: 'deposited', label: '🟣 Đặt cọc' },
  { value: 'sold', label: '🔴 Đã bán' },
  { value: 'locked', label: '⚫ Tạm khoá' },
];

const TYPE_OPTIONS = [
  { value: '', label: 'Loại BĐS' },
  { value: 'Biệt Thự', label: 'Biệt thự' },
  { value: 'Nhà Phố', label: 'Nhà phố' },
  { value: 'Căn Hộ', label: 'Căn hộ' },
];

const SUBDIVISION_OPTIONS = [
  { value: '', label: 'Phân khu' },
  { value: 'London', label: '🏙️ London' },
  { value: 'Paris', label: '🗼 Paris' },
  { value: 'Geneva', label: '🏔️ Geneva' },
];

const statusMap: Record<string, { label: string; cls: string }> = {
  available: { label: 'Còn hàng', cls: 'badge-available' },
  reserved: { label: 'Đặt chỗ', cls: 'badge-reserved' },
  deposited: { label: 'Đặt cọc', cls: 'badge-deposited' },
  sold: { label: 'Đã bán', cls: 'badge-sold' },
  locked: { label: 'Tạm khoá', cls: 'badge-locked' },
};

function formatPrice(n: number | null) {
  if (!n) return '—';
  if (n >= 1_000_000_000) return `₫ ${(n / 1_000_000_000).toFixed(1)} tỷ`;
  return `₫ ${(n / 1_000_000).toFixed(0)} tr`;
}

export default function GioHangPage() {
  const [search, setSearch] = useState('');
  const [statusFilter, setStatusFilter] = useState('');
  const [typeFilter, setTypeFilter] = useState('');
  const [subdivFilter, setSubdivFilter] = useState('');
  const [view, setView] = useState<'grid' | 'table'>('grid');
  const [selected, setSelected] = useState<typeof MOCK_PROPERTIES[0] | null>(null);

  const stats = useMemo(() => ({
    total: MOCK_PROPERTIES.length,
    available: MOCK_PROPERTIES.filter(p => p.status === 'available').length,
    reserved: MOCK_PROPERTIES.filter(p => p.status === 'reserved').length,
    deposited: MOCK_PROPERTIES.filter(p => p.status === 'deposited').length,
    sold: MOCK_PROPERTIES.filter(p => p.status === 'sold').length,
  }), []);

  const filtered = useMemo(() => MOCK_PROPERTIES.filter(p =>
    (!search || p.code.toLowerCase().includes(search.toLowerCase()) || (p.commercialCode ?? '').toLowerCase().includes(search.toLowerCase())) &&
    (!statusFilter || p.status === statusFilter) &&
    (!typeFilter || p.type === typeFilter) &&
    (!subdivFilter || p.subdivision === subdivFilter)
  ), [search, statusFilter, typeFilter, subdivFilter]);

  return (
    <>
      <div className="page-header">
        <div>
          <h1 style={{ fontSize: 18, fontWeight: 700 }}>🏘️ Giỏ Hàng — Ecocity Premia</h1>
          <p style={{ fontSize: 12, color: 'var(--text-muted)' }}>Quản lý bảng hàng theo thời gian thực</p>
        </div>
        <div className="flex gap-2">
          <button className={`btn btn-sm ${view === 'grid' ? 'btn-primary' : 'btn-ghost'}`} onClick={() => setView('grid')}>⊞ Lưới</button>
          <button className={`btn btn-sm ${view === 'table' ? 'btn-primary' : 'btn-ghost'}`} onClick={() => setView('table')}>☰ Bảng</button>
          <button className="btn btn-accent btn-sm">+ Thêm lô</button>
        </div>
      </div>

      <div className="page-body">
        {/* KPI Strip */}
        <div className="kpi-strip">
          {[
            { label: 'Tổng số lô', count: stats.total, color: 'var(--text-primary)', active: !statusFilter },
            { label: 'Còn hàng', count: stats.available, color: 'var(--status-available)', active: statusFilter === 'available' },
            { label: 'Đặt chỗ', count: stats.reserved, color: 'var(--status-reserved)', active: statusFilter === 'reserved' },
            { label: 'Đặt cọc', count: stats.deposited, color: 'var(--status-deposited)', active: statusFilter === 'deposited' },
            { label: 'Đã bán', count: stats.sold, color: 'var(--status-sold)', active: statusFilter === 'sold' },
          ].map(item => (
            <div key={item.label}
              className={`kpi-item ${item.active ? 'active' : ''}`}
              onClick={() => setStatusFilter(item.label === 'Tổng số lô' ? '' : item.label === 'Còn hàng' ? 'available' : item.label === 'Đặt chỗ' ? 'reserved' : item.label === 'Đặt cọc' ? 'deposited' : 'sold')}>
              <div className="kpi-count" style={{ color: item.color }}>{item.count}</div>
              <div className="kpi-label">{item.label}</div>
            </div>
          ))}
        </div>

        {/* Filter Bar */}
        <div className="filter-bar">
          <div className="search-bar" style={{ flex: 1, minWidth: 200 }}>
            <span>🔍</span>
            <input placeholder="Tìm theo mã lô, ký hiệu..." value={search} onChange={e => setSearch(e.target.value)} />
          </div>
          <select className="form-input" style={{ width: 160 }} value={subdivFilter} onChange={e => setSubdivFilter(e.target.value)}>
            {SUBDIVISION_OPTIONS.map(o => <option key={o.value} value={o.value}>{o.label}</option>)}
          </select>
          <select className="form-input" style={{ width: 160 }} value={typeFilter} onChange={e => setTypeFilter(e.target.value)}>
            {TYPE_OPTIONS.map(o => <option key={o.value} value={o.value}>{o.label}</option>)}
          </select>
          <select className="form-input" style={{ width: 180 }} value={statusFilter} onChange={e => setStatusFilter(e.target.value)}>
            {STATUS_OPTIONS.map(o => <option key={o.value} value={o.value}>{o.label}</option>)}
          </select>
          <span style={{ fontSize: 12, color: 'var(--text-muted)', whiteSpace: 'nowrap' }}>
            {filtered.length} / {MOCK_PROPERTIES.length} lô
          </span>
        </div>

        {/* Grid View */}
        {view === 'grid' && (
          <div className="grid-auto">
            {filtered.map(p => {
              const s = statusMap[p.status];
              return (
                <div key={p.id} className="property-card" onClick={() => setSelected(p)}>
                  <div className="card-top">
                    <div>
                      <div className="property-code">{p.commercialCode || p.code}</div>
                      <div className="property-type">{p.code} · {p.subdivision}</div>
                    </div>
                    <span className={`badge ${s.cls}`}>{s.label}</span>
                  </div>
                  <div className="card-body">
                    <div className="property-stat">
                      <span className="property-stat-label">Loại</span>
                      <span className="property-stat-value">{p.type}</span>
                    </div>
                    <div className="property-stat">
                      <span className="property-stat-label">Diện tích đất</span>
                      <span className="property-stat-value">{p.area} m²</span>
                    </div>
                    <div className="property-stat">
                      <span className="property-stat-label">Mặt tiền</span>
                      <span className="property-stat-value">{p.frontage} m</span>
                    </div>
                    <div className="property-stat">
                      <span className="property-stat-label">Hướng</span>
                      <span className="property-stat-value">{p.dir}</span>
                    </div>
                    <div className="property-stat">
                      <span className="property-stat-label">Thi công</span>
                      <span className="property-stat-value" style={{ fontSize: 12, color: 'var(--text-secondary)' }}>{p.construction}</span>
                    </div>
                    <div style={{ borderTop: '1px solid var(--border)', paddingTop: 10, marginTop: 8 }}>
                      <div className="property-price">{formatPrice(p.price)}</div>
                      {p.rumorMin && <div className="property-rumor">Rumor: {formatPrice(p.rumorMin)} – {formatPrice(p.rumorMax)}</div>}
                    </div>
                  </div>
                </div>
              );
            })}
          </div>
        )}

        {/* Table View */}
        {view === 'table' && (
          <div className="table-wrapper">
            <table>
              <thead>
                <tr>
                  <th>Mã KT</th>
                  <th>Mã TM</th>
                  <th>Phân khu</th>
                  <th>Loại</th>
                  <th>Diện tích (m²)</th>
                  <th>Mặt tiền</th>
                  <th>Hướng</th>
                  <th>Giá bán</th>
                  <th>Giá Rumor</th>
                  <th>Thi công</th>
                  <th>Trạng thái</th>
                  <th></th>
                </tr>
              </thead>
              <tbody>
                {filtered.map(p => {
                  const s = statusMap[p.status];
                  return (
                    <tr key={p.id}>
                      <td><span style={{ fontWeight: 700, color: 'var(--accent)' }}>{p.code}</span></td>
                      <td>{p.commercialCode || '—'}</td>
                      <td>{p.subdivision}</td>
                      <td>{p.type}</td>
                      <td style={{ textAlign: 'right' }}>{p.area}</td>
                      <td style={{ textAlign: 'right' }}>{p.frontage} m</td>
                      <td>{p.dir}</td>
                      <td style={{ textAlign: 'right', fontWeight: 700 }}>{formatPrice(p.price)}</td>
                      <td style={{ textAlign: 'right', color: 'var(--text-secondary)' }}>
                        {p.rumorMin ? `${formatPrice(p.rumorMin)} - ${formatPrice(p.rumorMax)}` : '—'}
                      </td>
                      <td style={{ color: 'var(--text-secondary)', fontSize: 12 }}>{p.construction}</td>
                      <td><span className={`badge ${s.cls}`}>{s.label}</span></td>
                      <td>
                        <button className="btn btn-ghost btn-sm" onClick={() => setSelected(p)}>Chi tiết</button>
                      </td>
                    </tr>
                  );
                })}
              </tbody>
            </table>
          </div>
        )}

        {/* Detail Modal */}
        {selected && (
          <div className="modal-backdrop" onClick={() => setSelected(null)}>
            <div className="modal" onClick={e => e.stopPropagation()}>
              <div className="modal-header">
                <div>
                  <div className="modal-title">
                    {selected.commercialCode || selected.code}
                    <span className={`badge ${statusMap[selected.status].cls}`} style={{ marginLeft: 10 }}>
                      {statusMap[selected.status].label}
                    </span>
                  </div>
                  <div style={{ fontSize: 12, color: 'var(--text-muted)', marginTop: 2 }}>
                    Mã kỹ thuật: {selected.code} · {selected.subdivision}
                  </div>
                </div>
                <button onClick={() => setSelected(null)} className="btn btn-ghost btn-sm">✕</button>
              </div>
              <div className="modal-body">
                <div className="grid-2" style={{ gap: 12 }}>
                  {[
                    { label: 'Loại BĐS', value: selected.type },
                    { label: 'Phân khu', value: selected.subdivision },
                    { label: 'Diện tích đất', value: `${selected.area} m²` },
                    { label: 'Diện tích sàn', value: `${selected.floor} m²` },
                    { label: 'Mặt tiền', value: `${selected.frontage} m` },
                    { label: 'Hướng', value: selected.dir },
                    { label: 'Tiến độ thi công', value: selected.construction },
                    { label: 'Pháp lý', value: selected.legal },
                  ].map(item => (
                    <div key={item.label} style={{ background: 'var(--surface)', borderRadius: 8, padding: '10px 14px' }}>
                      <div style={{ fontSize: 11, color: 'var(--text-muted)', marginBottom: 4 }}>{item.label}</div>
                      <div style={{ fontSize: 14, fontWeight: 600 }}>{item.value}</div>
                    </div>
                  ))}
                </div>

                <div style={{ marginTop: 16, background: 'rgba(232,160,32,0.1)', border: '1px solid rgba(232,160,32,0.3)', borderRadius: 12, padding: 16 }}>
                  <div style={{ fontSize: 12, color: 'var(--accent)', marginBottom: 4 }}>GIÁ CHUYỂN NHƯỢNG</div>
                  <div style={{ fontSize: 28, fontWeight: 800 }}>{formatPrice(selected.price)}</div>
                  <div style={{ fontSize: 12, color: 'var(--text-muted)', marginTop: 4 }}>
                    Đơn giá: {formatPrice(Math.round(selected.price / selected.area * 1000) / 1000)}/m²
                  </div>
                  {selected.rumorMin && (
                    <div style={{ fontSize: 12, color: 'var(--text-secondary)', marginTop: 4 }}>
                      Giá Rumor: {formatPrice(selected.rumorMin)} — {formatPrice(selected.rumorMax)}
                    </div>
                  )}
                </div>
              </div>
              <div className="modal-footer">
                <button className="btn btn-ghost" onClick={() => setSelected(null)}>Đóng</button>
                <button className="btn btn-primary">Tạo giao dịch</button>
                {selected.status === 'available' && (
                  <button className="btn btn-accent">Đặt chỗ ngay</button>
                )}
              </div>
            </div>
          </div>
        )}
      </div>
    </>
  );
}
