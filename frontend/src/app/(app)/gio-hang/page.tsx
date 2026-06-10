'use client';
import { useState, useMemo, useEffect, useRef } from 'react';
import toast from 'react-hot-toast';
import { propertiesApi } from '@/lib/api';
import { useRouter } from 'next/navigation';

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
  const router = useRouter();
  const [search, setSearch] = useState('');
  const [statusFilter, setStatusFilter] = useState('');
  const [typeFilter, setTypeFilter] = useState('');
  const [subdivFilter, setSubdivFilter] = useState('');
  const [view, setView] = useState<'grid' | 'table'>('grid');
  const [selected, setSelected] = useState<any | null>(null);
  
  const [properties, setProperties] = useState<any[]>([]);
  const [loading, setLoading] = useState(true);

  const fileInputRef = useRef<HTMLInputElement>(null);

  const fetchProperties = () => {
    setLoading(true);
    propertiesApi.list({ pageSize: 100 })
      .then(res => {
        const items = res.data?.data?.items || [];
        const mapped = items.map((p: any) => ({
          id: p.propertyId,
          code: p.technicalCode,
          commercialCode: p.commercialCode,
          subdivision: p.subdivision,
          type: p.propertyType,
          area: p.landArea,
          floor: p.floorArea,
          frontage: p.frontage,
          dir: p.direction,
          price: p.officialPrice,
          rumorMin: p.priceRumorMin,
          rumorMax: p.priceRumorMax,
          status: (p.saleStatus || '').toLowerCase(),
          construction: p.constructionStatus,
          legal: p.legalStatus || 'Đã có sổ',
          floorNo: p.floor,
          buildingBlock: p.buildingBlock,
          bedrooms: p.bedrooms,
          bathrooms: p.bathrooms,
          balconyDir: p.balconyDirection
        }));

        setProperties(mapped);
      })
      .catch(err => console.error(err))
      .finally(() => setLoading(false));
  };

  useEffect(() => {
    fetchProperties();
  }, []);

  const handleImport = async (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (!file) return;

    const formData = new FormData();
    formData.append('file', file);

    const toastId = toast.loading('Đang import dữ liệu...');
    try {
      const res = await propertiesApi.import(formData);
      const data = res.data?.data;
      if (data) {
        toast.success(`Import thành công! Đã thêm ${data.successCount} / ${data.totalRows} SP.`, { id: toastId });
        if (data.errorCount > 0) {
           console.warn('Import errors:', data.errors);
           toast.error(`${data.errorCount} lỗi xảy ra. Xem console để biết chi tiết.`, { duration: 5000 });
        }
        fetchProperties();
      }
    } catch (err: any) {
      toast.error(err.response?.data?.message || 'Lỗi khi import file Excel', { id: toastId });
    } finally {
      if (fileInputRef.current) fileInputRef.current.value = '';
    }
  };

  const handleDownloadTemplate = async () => {
    try {
      const res = await propertiesApi.downloadImportTemplate();
      const url = window.URL.createObjectURL(new Blob([res.data]));
      const link = document.createElement('a');
      link.href = url;
      link.setAttribute('download', 'Template_Import_BDS.xlsx');
      document.body.appendChild(link);
      link.click();
      link.remove();
    } catch (err) {
      toast.error('Lỗi khi tải file mẫu');
    }
  };

  const stats = useMemo(() => ({
    total: properties.length,
    available: properties.filter(p => p.status === 'available').length,
    reserved: properties.filter(p => p.status === 'reserved').length,
    deposited: properties.filter(p => p.status === 'deposited').length,
    sold: properties.filter(p => p.status === 'sold').length,
  }), [properties]);

  const filtered = useMemo(() => properties.filter(p =>
    (!search || p.code.toLowerCase().includes(search.toLowerCase()) || (p.commercialCode ?? '').toLowerCase().includes(search.toLowerCase())) &&
    (!statusFilter || p.status === statusFilter) &&
    (!typeFilter || p.type === typeFilter) &&
    (!subdivFilter || p.subdivision === subdivFilter)
  ), [search, statusFilter, typeFilter, subdivFilter, properties]);

  const dynamicSubdivisionOptions = useMemo(() => {
    const subdivs = Array.from(new Set(properties.map(p => p.subdivision))).filter(Boolean);
    return [
      { value: '', label: 'Phân khu' },
      ...subdivs.map(s => {
        let label = `📍 ${s}`;
        if (s === 'London') label = '🏙️ London';
        if (s === 'Paris') label = '🗼 Paris';
        if (s === 'Geneva') label = '🏔️ Geneva';
        if (s === 'Milano') label = '🍷 Milano';
        if (s === 'Madrid') label = '☀️ Madrid';
        return { value: s as string, label };
      })
    ];
  }, [properties]);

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
          <button className="btn btn-ghost btn-sm" onClick={handleDownloadTemplate}>📄 Tải File Mẫu</button>
          <input type="file" ref={fileInputRef} onChange={handleImport} accept=".xlsx,.xls" style={{ display: 'none' }} />
          <button className="btn btn-accent btn-sm" onClick={() => fileInputRef.current?.click()}>+ Nhập Excel</button>
        </div>
      </div>

      <div className="page-body">
        {/* KPI Strip */}
        <div className="kpi-strip">
          {[
            { label: 'Tổng SP', count: stats.total, color: 'var(--text-primary)', active: !statusFilter },
            { label: 'Còn hàng', count: stats.available, color: 'var(--status-available)', active: statusFilter === 'available' },
            { label: 'Đặt chỗ', count: stats.reserved, color: 'var(--status-reserved)', active: statusFilter === 'reserved' },
            { label: 'Đặt cọc', count: stats.deposited, color: 'var(--status-deposited)', active: statusFilter === 'deposited' },
            { label: 'Đã bán', count: stats.sold, color: 'var(--status-sold)', active: statusFilter === 'sold' },
          ].map(item => (
            <div key={item.label}
              className={`kpi-item ${item.active ? 'active' : ''}`}
              onClick={() => setStatusFilter(item.label === 'Tổng SP' ? '' : item.label === 'Còn hàng' ? 'available' : item.label === 'Đặt chỗ' ? 'reserved' : item.label === 'Đặt cọc' ? 'deposited' : 'sold')}>
              <div className="kpi-count" style={{ color: item.color }}>{item.count}</div>
              <div className="kpi-label">{item.label}</div>
            </div>
          ))}
        </div>

        {/* Filter Bar */}
        <div className="filter-bar">
          <div className="search-bar" style={{ flex: 1, minWidth: 200 }}>
            <span>🔍</span>
            <input placeholder="Tìm theo mã căn/lô..." value={search} onChange={e => setSearch(e.target.value)} />
          </div>
          <select className="form-input" style={{ width: 160 }} value={subdivFilter} onChange={e => setSubdivFilter(e.target.value)}>
            {dynamicSubdivisionOptions.map(o => <option key={o.value} value={o.value}>{o.label}</option>)}
          </select>
          <select className="form-input" style={{ width: 160 }} value={typeFilter} onChange={e => setTypeFilter(e.target.value)}>
            {TYPE_OPTIONS.map(o => <option key={o.value} value={o.value}>{o.label}</option>)}
          </select>
          <select className="form-input" style={{ width: 180 }} value={statusFilter} onChange={e => setStatusFilter(e.target.value)}>
            {STATUS_OPTIONS.map(o => <option key={o.value} value={o.value}>{o.label}</option>)}
          </select>
          <span style={{ fontSize: 12, color: 'var(--text-muted)', whiteSpace: 'nowrap' }}>
            {filtered.length} / {properties.length} SP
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
                      <span className="property-stat-label">Diện tích</span>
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
                    { label: 'Phân khu / Tòa', value: selected.buildingBlock ? `${selected.subdivision} - Tòa ${selected.buildingBlock}` : selected.subdivision },
                    { label: 'Diện tích thông thủy', value: `${selected.floor} m²`, condition: selected.type === 'Căn hộ' || selected.type === 'Căn Hộ' },
                    { label: 'Tầng', value: selected.floorNo, condition: selected.floorNo != null },
                    { label: 'Phòng ngủ', value: selected.bedrooms, condition: selected.bedrooms != null },
                    { label: 'Phòng tắm', value: selected.bathrooms, condition: selected.bathrooms != null },
                    { label: 'Hướng ban công', value: selected.balconyDir, condition: selected.balconyDir != null },
                    { label: 'Diện tích đất', value: `${selected.area} m²`, condition: selected.type !== 'Căn hộ' && selected.type !== 'Căn Hộ' },
                    { label: 'Diện tích sàn', value: selected.floor ? `${selected.floor} m²` : '—', condition: selected.type !== 'Căn hộ' && selected.type !== 'Căn Hộ' },
                    { label: 'Mặt tiền', value: selected.frontage ? `${selected.frontage} m` : '—', condition: selected.type !== 'Căn hộ' && selected.type !== 'Căn Hộ' },
                    { label: 'Hướng', value: selected.dir, condition: selected.dir != null },
                    { label: 'Tiến độ thi công', value: selected.construction },
                    { label: 'Pháp lý', value: selected.legal },
                  ].filter((item: any) => item.condition === undefined || item.condition).map((item: any) => (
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
                <button className="btn btn-primary" onClick={() => router.push(`/giao-dich?propertyId=${selected.id}`)}>Tạo giao dịch</button>
                {selected.status === 'available' && (
                  <button className="btn btn-accent" onClick={async () => {
                    try {
                      await propertiesApi.updateStatus(selected.id, { newStatus: 'Reserved' });
                      toast.success('Đã đặt chỗ thành công!');
                      setSelected(null);
                      fetchProperties();
                    } catch (e: any) {
                      toast.error(e.response?.data?.message || 'Có lỗi khi đặt chỗ');
                    }
                  }}>Đặt chỗ ngay</button>
                )}
                {selected.status === 'reserved' && (
                  <button className="btn btn-ghost" style={{ color: 'hsl(0 84% 60%)' }} onClick={async () => {
                    if (confirm('Bạn có chắc chắn muốn hủy đặt chỗ sản phẩm này?')) {
                      try {
                        await propertiesApi.updateStatus(selected.id, { newStatus: 'Available' });
                        toast.success('Đã hủy đặt chỗ thành công!');
                        setSelected(null);
                        fetchProperties();
                      } catch (e: any) {
                        toast.error(e.response?.data?.message || 'Có lỗi khi hủy đặt chỗ');
                      }
                    }
                  }}>Hủy đặt chỗ</button>
                )}
              </div>
            </div>
          </div>
        )}
      </div>
    </>
  );
}
