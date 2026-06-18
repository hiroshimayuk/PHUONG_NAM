'use client';
import { useState, useEffect, useCallback, useRef } from 'react';
import { transactionsApi, propertiesApi, customersApi } from '@/lib/api';
import { useAuth } from '@/contexts/AuthContext';
import { useSearchParams } from 'next/navigation';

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
  contractUrl?: string;
  createdAt: string;
  approvedAt?: string;
}

import FileUpload from '@/components/FileUpload';

const STATUS_BADGE: Record<string, { cls: string; label: string }> = {
  Draft:           { cls: 'badge-locked',    label: 'Nháp' },
  PendingApproval: { cls: 'badge-reserved',  label: 'Chờ duyệt' },
  Approved:        { cls: 'badge-deposited', label: 'Đã duyệt' },
  Deposited:       { cls: 'badge-deposited', label: 'Đặt cọc' },
  Contracted:      { cls: 'badge-available', label: 'Đã ký HĐ' },
  Completed:       { cls: 'badge-sold',      label: 'Hoàn tất' },
  Cancelled:       { cls: 'badge-locked',    label: 'Đã hủy' },
};

function fmtMoney(v: number) {
  if (v >= 1_000_000_000) return `₫ ${(v / 1_000_000_000).toFixed(2)} tỷ`;
  if (v >= 1_000_000)     return `₫ ${(v / 1_000_000).toFixed(0)} tr`;
  return `₫ ${v.toLocaleString('vi-VN')}`;
}

// ─── Create Transaction Modal ─────────────────────────────────────────────────
function CreateTransactionModal({ onClose, onCreated, initialPropertyId }: { onClose: () => void; onCreated: () => void; initialPropertyId?: string }) {
  const [form, setForm] = useState({
    propertyId: initialPropertyId || '', customerId: '', agreedPrice: '',
    deposit: '', installment1Pct: '30', bankLoanPct: '70',
  });
  const [properties, setProperties] = useState<{propertyId: number; technicalCode: string; commercialCode?: string; subdivisionName: string; officialPrice?: number; saleStatus: string}[]>([]);
  const [customers,  setCustomers]  = useState<{customerId: number; fullName: string; phoneNumber: string}[]>([]);
  const [saving, setSaving] = useState(false);
  const [error,  setError]  = useState('');

  useEffect(() => {
    propertiesApi.list({ pageSize: 500 })
      .then(r => {
        const items = r.data?.data?.items ?? [];
        setProperties(items.filter((p: any) => p.saleStatus === 'Available' || p.saleStatus === 'Reserved'));
      });
    customersApi.list({ pageSize: 100 })
      .then(r => setCustomers(r.data?.data?.items ?? []));
  }, []);

  // Auto-fill price when property selected
  useEffect(() => {
    const prop = properties.find(p => String(p.propertyId) === form.propertyId);
    if (prop?.officialPrice) setForm(f => ({ ...f, agreedPrice: String(prop.officialPrice) }));
  }, [form.propertyId, properties]);

  const price = parseFloat(form.agreedPrice) || 0;
  const deposit = parseFloat(form.deposit) || 100_000_000;
  const inst1 = price * (parseFloat(form.installment1Pct) / 100);
  const bank  = price * (parseFloat(form.bankLoanPct)   / 100);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!form.propertyId || !form.customerId || !price) {
      setError('Vui lòng điền đầy đủ thông tin.'); return;
    }
    setSaving(true); setError('');
    try {
      await transactionsApi.create({
        propertyId: Number(form.propertyId),
        customerId: Number(form.customerId),
        agreedPrice: price,
        paymentSchedules: [
          { installmentNo: 1, description: 'Tiền đặt cọc',  amount: deposit, dueDate: new Date().toISOString().slice(0,10), paymentMethod: 'TRANSFER' },
          { installmentNo: 2, description: `Đợt 1 (${form.installment1Pct}%)`, percentage: parseFloat(form.installment1Pct), amount: inst1, dueDate: new Date(Date.now() + 30*86400000).toISOString().slice(0,10), paymentMethod: 'TRANSFER' },
          { installmentNo: 3, description: `Ngân hàng (${form.bankLoanPct}%)`,  percentage: parseFloat(form.bankLoanPct),   amount: bank,  dueDate: new Date(Date.now() + 90*86400000).toISOString().slice(0,10), paymentMethod: 'BANK_LOAN' },
        ],
      });
      onCreated(); onClose();
    } catch (err: unknown) {
      const e = err as { response?: { data?: { message?: string } } };
      setError(e.response?.data?.message ?? 'Có lỗi xảy ra');
    } finally { setSaving(false); }
  };

  return (
    <div className="modal-backdrop" onClick={onClose}>
      <div className="modal" onClick={e => e.stopPropagation()} style={{ maxWidth: 600 }}>
        <div className="modal-header">
          <h2 style={{ fontSize: 16, fontWeight: 700 }}>📝 Tạo Giao dịch mới</h2>
          <button className="modal-close" onClick={onClose}>✕</button>
        </div>
        <form onSubmit={handleSubmit} style={{ display: 'flex', flexDirection: 'column', gap: '1rem' }}>
          {error && <div style={{ padding: '0.75rem', background: 'hsl(0 84% 60% / 0.1)', border: '1px solid hsl(0 84% 60% / 0.3)', borderRadius: 8, color: 'hsl(0 84% 60%)', fontSize: 13 }}>{error}</div>}

          <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '1rem' }}>
            <div className="form-group">
              <label className="form-label">Sản phẩm (Còn hàng / Đã cọc) *</label>
              <select className="form-input" required value={form.propertyId} onChange={e => setForm(f => ({ ...f, propertyId: e.target.value }))}>
                <option value="">-- Chọn SP --</option>
                {properties.map(p => (
                  <option key={p.propertyId} value={p.propertyId}>
                    {p.commercialCode || p.technicalCode} — {p.subdivisionName}
                    {p.officialPrice ? ` (${fmtMoney(p.officialPrice)})` : ''}
                  </option>
                ))}
              </select>
            </div>
            <div className="form-group">
              <label className="form-label">Khách hàng *</label>
              <select className="form-input" required value={form.customerId} onChange={e => setForm(f => ({ ...f, customerId: e.target.value }))}>
                <option value="">-- Chọn khách --</option>
                {customers.map(c => (
                  <option key={c.customerId} value={c.customerId}>{c.fullName} ({c.phoneNumber})</option>
                ))}
              </select>
            </div>
          </div>

          <div className="form-group">
            <label className="form-label">Giá thoả thuận (₫) *</label>
            <input className="form-input" type="number" required value={form.agreedPrice}
              onChange={e => setForm(f => ({ ...f, agreedPrice: e.target.value }))}
              placeholder="8500000000" />
          </div>

          {/* Payment schedule */}
          <div style={{ background: 'var(--bg-tertiary)', borderRadius: 10, padding: '1rem' }}>
            <div style={{ fontWeight: 600, marginBottom: '0.75rem', fontSize: 13 }}>📅 Lịch thanh toán</div>
            <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr 1fr', gap: '0.75rem' }}>
              <div className="form-group" style={{ marginBottom: 0 }}>
                <label className="form-label" style={{ fontSize: 11 }}>Tiền cọc (₫)</label>
                <input className="form-input" type="number" value={form.deposit || 100000000}
                  onChange={e => setForm(f => ({ ...f, deposit: e.target.value }))} />
              </div>
              <div className="form-group" style={{ marginBottom: 0 }}>
                <label className="form-label" style={{ fontSize: 11 }}>Đợt 1 (%)</label>
                <input className="form-input" type="number" min="0" max="100" value={form.installment1Pct}
                  onChange={e => setForm(f => ({ ...f, installment1Pct: e.target.value }))} />
              </div>
              <div className="form-group" style={{ marginBottom: 0 }}>
                <label className="form-label" style={{ fontSize: 11 }}>Ngân hàng (%)</label>
                <input className="form-input" type="number" min="0" max="100" value={form.bankLoanPct}
                  onChange={e => setForm(f => ({ ...f, bankLoanPct: e.target.value }))} />
              </div>
            </div>
            {price > 0 && (
              <div style={{ marginTop: '0.75rem', fontSize: 12, color: 'var(--text-secondary)', display: 'flex', gap: '1rem', flexWrap: 'wrap' }}>
                <span>Cọc: <b>{fmtMoney(deposit)}</b></span>
                <span>Đợt 1: <b>{fmtMoney(inst1)}</b></span>
                <span>NH: <b>{fmtMoney(bank)}</b></span>
                <span style={{ color: 'var(--accent-blue)', fontWeight: 700 }}>Tổng: {fmtMoney(price)}</span>
              </div>
            )}
          </div>

          <div style={{ display: 'flex', gap: '0.75rem', justifyContent: 'flex-end' }}>
            <button type="button" className="btn btn-ghost" onClick={onClose}>Hủy</button>
            <button type="submit" className="btn btn-primary" disabled={saving}>
              {saving ? 'Đang tạo...' : '✓ Tạo giao dịch'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}

// ─── Main Page ─────────────────────────────────────────────────────────────────
export default function GiaoDichPage() {
  const { user } = useAuth();
  const [txs, setTxs] = useState<Transaction[]>([]);
  const [total, setTotal] = useState(0);
  const [page, setPage] = useState(1);
  const [totalPages, setTotalPages] = useState(1);
  const [statusFilter, setStatusFilter] = useState('');
  const [loading, setLoading] = useState(true);
  const [showCreate, setShowCreate] = useState(false);
  const [showUploadFor, setShowUploadFor] = useState<number | null>(null);
  const [approvingId, setApprovingId] = useState<number | null>(null);
  const searchParams = useSearchParams();
  const initialPropertyId = searchParams.get('propertyId');

  useEffect(() => {
    if (initialPropertyId) setShowCreate(true);
  }, [initialPropertyId]);

  const fetchTxs = useCallback(async (p = 1) => {
    setLoading(true);
    try {
      const res = await transactionsApi.list({ page: p, pageSize: 15, status: statusFilter || undefined });
      const data = res.data?.data;
      setTxs(data?.items ?? []);
      setTotal(data?.totalCount ?? 0);
      setTotalPages(data?.totalPages ?? 1);
      setPage(p);
    } catch (e) { console.error(e); }
    finally { setLoading(false); }
  }, [statusFilter]);

  useEffect(() => { fetchTxs(1); }, [fetchTxs]);

  const handleApprove = async (id: number, decision: string) => {
    setApprovingId(id);
    try { await transactionsApi.updateStatus(id, { decision }); fetchTxs(page); }
    catch (e) { console.error(e); }
    finally { setApprovingId(null); }
  };

  const handleDownloadPdf = async (id: number) => {
    try {
      const res = await transactionsApi.downloadContractPdf(id);
      const url = window.URL.createObjectURL(new Blob([res.data]));
      const link = document.createElement('a');
      link.href = url;
      link.setAttribute('download', `HopDong_GD${id.toString().padStart(6, '0')}.pdf`);
      document.body.appendChild(link);
      link.click();
      link.remove();
      window.URL.revokeObjectURL(url);
    } catch (e) {
      console.error("Lỗi khi tải PDF:", e);
      alert("Có lỗi xảy ra khi tạo file PDF Hợp đồng.");
    }
  };

  const totalValue  = txs.reduce((s, t) => s + t.finalPrice,    0);
  const pendingCount = txs.filter(t => t.status === 'PendingApproval').length;
  const doneCount    = txs.filter(t => t.status === 'Completed').length;

  return (
    <>
      <div className="page-header">
        <div>
          <h1 style={{ fontSize: 18, fontWeight: 700 }}>📝 Quản lý Giao dịch</h1>
          <p style={{ fontSize: 12, color: 'var(--text-muted)' }}>
            Tổng {total} giao dịch — {totalPages} trang
          </p>
        </div>
        <button className="btn btn-accent btn-sm" id="btn-create-transaction" onClick={() => setShowCreate(true)}>
          + Tạo giao dịch
        </button>
      </div>

      <div className="page-body">
        {/* Stats */}
        <div className="grid-4 mb-4">
          {[
            { label: 'Tổng giao dịch', value: String(total), color: 'blue', icon: '📝' },
            { label: 'Tổng giá trị (trang)', value: fmtMoney(totalValue), color: 'green', icon: '💰' },
            { label: 'Chờ phê duyệt', value: String(pendingCount), color: 'gold', icon: '⏳' },
            { label: 'Hoàn tất', value: String(doneCount), color: 'purple', icon: '✅' },
          ].map(s => (
            <div key={s.label} className={`stat-card ${s.color}`}>
              <div style={{ fontSize: 24 }}>{s.icon}</div>
              <div className="stat-value" style={{ fontSize: s.label.includes('giá') ? '1.1rem' : undefined }}>{s.value}</div>
              <div className="stat-label">{s.label}</div>
            </div>
          ))}
        </div>

        {/* Filter */}
        <div className="filter-bar">
          <select className="form-input" style={{ width: 200 }} value={statusFilter} onChange={e => setStatusFilter(e.target.value)}>
            <option value="">Tất cả trạng thái</option>
            {Object.entries(STATUS_BADGE).map(([k, v]) => (
              <option key={k} value={k}>{v.label}</option>
            ))}
          </select>
          <button className="btn btn-ghost btn-sm" onClick={() => fetchTxs(1)}>🔄 Làm mới</button>
        </div>

        {/* Table */}
        <div className="table-wrapper">
          {loading ? (
            <div style={{ textAlign: 'center', padding: '3rem', color: 'var(--text-muted)' }}>Đang tải...</div>
          ) : txs.length === 0 ? (
            <div style={{ textAlign: 'center', padding: '3rem', color: 'var(--text-muted)' }}>
              <div style={{ fontSize: 48, marginBottom: 12 }}>📋</div>
              <div style={{ fontWeight: 600, marginBottom: 8 }}>Chưa có giao dịch</div>
              <div style={{ fontSize: 13 }}>Nhấn &ldquo;+ Tạo giao dịch&rdquo; để bắt đầu.</div>
            </div>
          ) : (
            <table>
              <thead>
                <tr>
                  <th>#</th>
                  <th>Sản phẩm</th>
                  <th>Khách hàng</th>
                  <th>Sales</th>
                  <th style={{ textAlign: 'right' }}>Giá TT</th>
                  <th style={{ textAlign: 'right' }}>Giảm giá</th>
                  <th style={{ textAlign: 'right' }}>Thực thu</th>
                  <th>Trạng thái</th>
                  <th>Ngày tạo</th>
                  <th>Thao tác</th>
                </tr>
              </thead>
              <tbody>
                {txs.map(t => {
                  const sb = STATUS_BADGE[t.status] ?? { cls: 'badge-locked', label: t.status };
                  return (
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
                      <td style={{ textAlign: 'right', color: t.discountAmount > 0 ? 'hsl(145 63% 42%)' : 'var(--text-muted)', fontSize: 12 }}>
                        {t.discountAmount > 0 ? `-${fmtMoney(t.discountAmount)}` : '—'}
                      </td>
                      <td style={{ textAlign: 'right', fontWeight: 700, color: 'var(--accent-blue)' }}>{fmtMoney(t.finalPrice)}</td>
                      <td><span className={`badge ${sb.cls}`}>{sb.label}</span></td>
                      <td style={{ fontSize: 12, color: 'var(--text-muted)' }}>{new Date(t.createdAt).toLocaleDateString('vi-VN')}</td>
                      <td>
                        <div className="flex gap-2">
                          {t.contractUrl ? (
                            <>
                              <a href={t.contractUrl} target="_blank" rel="noreferrer" className="btn btn-ghost btn-sm" style={{ fontSize: 11, color: 'var(--accent-blue)', paddingRight: 4 }}>📄 Xem file HĐ</a>
                              <button className="btn btn-ghost btn-sm" style={{ fontSize: 11, paddingLeft: 4, paddingRight: 4 }} title="Đổi file khác" onClick={() => setShowUploadFor(t.transactionId)}>🔄</button>
                            </>
                          ) : (
                            <button className="btn btn-ghost btn-sm" style={{ fontSize: 11 }} onClick={() => setShowUploadFor(t.transactionId)}>📎 Đính kèm file HĐ</button>
                          )}
                          <button className="btn btn-ghost btn-sm" style={{ fontSize: 11, color: 'var(--accent-purple)' }} onClick={() => handleDownloadPdf(t.transactionId)}>
                            📥 Sinh HĐ
                          </button>
                          {t.status === 'Draft' && (
                            <button className="btn btn-ghost btn-sm" style={{ fontSize: 11 }}
                              disabled={approvingId === t.transactionId}
                              onClick={() => handleApprove(t.transactionId, 'PendingApproval')}>
                              Gửi duyệt
                            </button>
                          )}
                          {t.status === 'PendingApproval' && user?.role !== 'Sales' && (
                            <>
                              <button className="btn btn-accent btn-sm" style={{ fontSize: 11 }}
                                disabled={approvingId === t.transactionId}
                                onClick={() => handleApprove(t.transactionId, 'Approved')}>
                                ✓ Duyệt
                              </button>
                              <button className="btn btn-ghost btn-sm" style={{ fontSize: 11, color: 'hsl(0 84% 60%)' }}
                                disabled={approvingId === t.transactionId}
                                onClick={() => handleApprove(t.transactionId, 'Cancelled')}>
                                ✗ Từ chối
                              </button>
                            </>
                          )}
                          {t.status === 'Approved' && user?.role !== 'Sales' && (
                            <button className="btn btn-accent btn-sm" style={{ fontSize: 11 }}
                              disabled={approvingId === t.transactionId}
                              onClick={() => handleApprove(t.transactionId, 'Completed')}>
                              Hoàn tất
                            </button>
                          )}
                        </div>
                      </td>
                    </tr>
                  );
                })}
              </tbody>
            </table>
          )}
        </div>

        {totalPages > 1 && (
          <div style={{ display: 'flex', justifyContent: 'center', gap: '0.5rem', marginTop: '1rem' }}>
            <button className="btn btn-ghost btn-sm" disabled={page === 1} onClick={() => fetchTxs(page - 1)}>← Trước</button>
            <span style={{ fontSize: 13, color: 'var(--text-muted)', lineHeight: '32px' }}>Trang {page} / {totalPages}</span>
            <button className="btn btn-ghost btn-sm" disabled={page === totalPages} onClick={() => fetchTxs(page + 1)}>Sau →</button>
          </div>
        )}
      </div>

      {showCreate && (
        <CreateTransactionModal onClose={() => setShowCreate(false)} onCreated={() => fetchTxs(1)} initialPropertyId={initialPropertyId || undefined} />
      )}

      {showUploadFor && (
        <div className="modal-backdrop" onClick={() => setShowUploadFor(null)}>
          <div className="modal" onClick={e => e.stopPropagation()} style={{ maxWidth: 400 }}>
            <div className="modal-header">
              <h2 style={{ fontSize: 16, fontWeight: 700 }}>📎 Đính kèm Hợp đồng</h2>
              <button className="modal-close" onClick={() => setShowUploadFor(null)}>✕</button>
            </div>
            <div style={{ marginTop: '1rem' }}>
              <FileUpload 
                accept=".pdf,.doc,.docx,.jpg,.png" 
                maxSizeMB={10}
                onUploadSuccess={async (url) => {
                  try {
                    await transactionsApi.updateContractFile(showUploadFor, url);
                    fetchTxs(page);
                    setShowUploadFor(null);
                  } catch (e) {
                    console.error("Lỗi khi cập nhật link hợp đồng:", e);
                  }
                }} 
              />
            </div>
          </div>
        </div>
      )}
    </>
  );
}
