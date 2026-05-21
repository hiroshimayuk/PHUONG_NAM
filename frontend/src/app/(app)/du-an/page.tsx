'use client';
import { useState, useEffect, useCallback } from 'react';
import { projectsApi } from '@/lib/api';

interface Project {
  projectId: number;
  projectCode: string;
  projectName: string;
  location?: string;
  isActive: boolean;
  subdivisionCount: number;
  totalUnits: number;
  createdAt: string;
}

interface SubdivisionDetail {
  subdivisionId: number;
  subdivisionCode: string;
  subdivisionName: string;
  totalUnits?: number;
  description?: string;
}

interface ProjectDetail {
  projectId: number;
  projectCode: string;
  projectName: string;
  location?: string;
  totalArea?: number;
  legalStatus?: string;
  startDate?: string;
  isActive: boolean;
  subdivisions: SubdivisionDetail[];
}

// ─── Create Project Modal ─────────────────────────────────────────────────────
function CreateProjectModal({ onClose, onCreated }: { onClose: () => void; onCreated: () => void }) {
  const [form, setForm] = useState({ projectCode: '', projectName: '', location: '', totalArea: '', legalStatus: '', startDate: '' });
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault(); setSaving(true); setError('');
    try {
      await projectsApi.create({
        projectCode: form.projectCode, projectName: form.projectName,
        location: form.location || undefined,
        totalArea: form.totalArea ? parseFloat(form.totalArea) : undefined,
        legalStatus: form.legalStatus || undefined,
        startDate: form.startDate || undefined,
      });
      onCreated(); onClose();
    } catch (err: unknown) {
      const e = err as { response?: { data?: { message?: string } } };
      setError(e.response?.data?.message ?? 'Có lỗi xảy ra');
    } finally { setSaving(false); }
  };

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal" onClick={e => e.stopPropagation()} style={{ maxWidth: 520 }}>
        <div className="modal-header">
          <h2 style={{ fontSize: 16, fontWeight: 700 }}>🏗️ Tạo Dự án mới</h2>
          <button className="modal-close" onClick={onClose}>✕</button>
        </div>
        <form onSubmit={handleSubmit} style={{ display: 'flex', flexDirection: 'column', gap: '0.875rem' }}>
          {error && <div style={{ padding: '0.75rem', background: 'hsl(0 84% 60% / 0.1)', border: '1px solid hsl(0 84% 60% / 0.3)', borderRadius: 8, color: 'hsl(0 84% 60%)', fontSize: 13 }}>{error}</div>}
          <div style={{ display: 'grid', gridTemplateColumns: '1fr 2fr', gap: '0.75rem' }}>
            <div className="form-group" style={{ marginBottom: 0 }}>
              <label className="form-label">Mã dự án *</label>
              <input className="form-input" required value={form.projectCode} onChange={e => setForm(f => ({ ...f, projectCode: e.target.value }))} placeholder="ECO01" />
            </div>
            <div className="form-group" style={{ marginBottom: 0 }}>
              <label className="form-label">Tên dự án *</label>
              <input className="form-input" required value={form.projectName} onChange={e => setForm(f => ({ ...f, projectName: e.target.value }))} placeholder="Ecocity Premia" />
            </div>
          </div>
          <div className="form-group">
            <label className="form-label">Vị trí</label>
            <input className="form-input" value={form.location} onChange={e => setForm(f => ({ ...f, location: e.target.value }))} placeholder="Long An, Việt Nam" />
          </div>
          <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '0.75rem' }}>
            <div className="form-group" style={{ marginBottom: 0 }}>
              <label className="form-label">Diện tích (ha)</label>
              <input className="form-input" type="number" value={form.totalArea} onChange={e => setForm(f => ({ ...f, totalArea: e.target.value }))} placeholder="150" />
            </div>
            <div className="form-group" style={{ marginBottom: 0 }}>
              <label className="form-label">Ngày khởi công</label>
              <input className="form-input" type="date" value={form.startDate} onChange={e => setForm(f => ({ ...f, startDate: e.target.value }))} />
            </div>
          </div>
          <div className="form-group">
            <label className="form-label">Tình trạng pháp lý</label>
            <input className="form-input" value={form.legalStatus} onChange={e => setForm(f => ({ ...f, legalStatus: e.target.value }))} placeholder="Đã có 1/500" />
          </div>
          <div style={{ display: 'flex', gap: '0.75rem', justifyContent: 'flex-end' }}>
            <button type="button" className="btn btn-ghost" onClick={onClose}>Hủy</button>
            <button type="submit" className="btn btn-primary" disabled={saving}>{saving ? 'Đang tạo...' : 'Tạo dự án'}</button>
          </div>
        </form>
      </div>
    </div>
  );
}

// ─── Add Subdivision Modal ────────────────────────────────────────────────────
function AddSubdivisionModal({ projectId, onClose, onCreated }: { projectId: number; onClose: () => void; onCreated: () => void }) {
  const [form, setForm] = useState({ subdivisionCode: '', subdivisionName: '', totalUnits: '', description: '' });
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault(); setSaving(true); setError('');
    try {
      await projectsApi.addSubdivision(projectId, {
        projectId, subdivisionCode: form.subdivisionCode, subdivisionName: form.subdivisionName,
        totalUnits: form.totalUnits ? parseInt(form.totalUnits) : undefined,
        description: form.description || undefined,
      });
      onCreated(); onClose();
    } catch (err: unknown) {
      const e = err as { response?: { data?: { message?: string } } };
      setError(e.response?.data?.message ?? 'Có lỗi xảy ra');
    } finally { setSaving(false); }
  };

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal" onClick={e => e.stopPropagation()} style={{ maxWidth: 480 }}>
        <div className="modal-header">
          <h2 style={{ fontSize: 16, fontWeight: 700 }}>+ Thêm Phân khu</h2>
          <button className="modal-close" onClick={onClose}>✕</button>
        </div>
        <form onSubmit={handleSubmit} style={{ display: 'flex', flexDirection: 'column', gap: '0.875rem' }}>
          {error && <div style={{ padding: '0.75rem', background: 'hsl(0 84% 60% / 0.1)', border: '1px solid hsl(0 84% 60% / 0.3)', borderRadius: 8, color: 'hsl(0 84% 60%)', fontSize: 13 }}>{error}</div>}
          <div style={{ display: 'grid', gridTemplateColumns: '1fr 2fr', gap: '0.75rem' }}>
            <div className="form-group" style={{ marginBottom: 0 }}>
              <label className="form-label">Mã PK *</label>
              <input className="form-input" required value={form.subdivisionCode} onChange={e => setForm(f => ({ ...f, subdivisionCode: e.target.value }))} placeholder="LDN" />
            </div>
            <div className="form-group" style={{ marginBottom: 0 }}>
              <label className="form-label">Tên phân khu *</label>
              <input className="form-input" required value={form.subdivisionName} onChange={e => setForm(f => ({ ...f, subdivisionName: e.target.value }))} placeholder="London" />
            </div>
          </div>
          <div className="form-group">
            <label className="form-label">Số lô</label>
            <input className="form-input" type="number" value={form.totalUnits} onChange={e => setForm(f => ({ ...f, totalUnits: e.target.value }))} placeholder="120" />
          </div>
          <div className="form-group">
            <label className="form-label">Mô tả</label>
            <textarea className="form-input" rows={2} value={form.description} onChange={e => setForm(f => ({ ...f, description: e.target.value }))} style={{ resize: 'vertical' }} />
          </div>
          <div style={{ display: 'flex', gap: '0.75rem', justifyContent: 'flex-end' }}>
            <button type="button" className="btn btn-ghost" onClick={onClose}>Hủy</button>
            <button type="submit" className="btn btn-primary" disabled={saving}>{saving ? 'Đang thêm...' : 'Thêm phân khu'}</button>
          </div>
        </form>
      </div>
    </div>
  );
}

// ─── Project Detail Panel ─────────────────────────────────────────────────────
function ProjectDetailPanel({ project, onAddSubdivision }: { project: ProjectDetail; onAddSubdivision: () => void }) {
  return (
    <div className="card" style={{ marginTop: '1rem' }}>
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '1rem' }}>
        <div>
          <span style={{ fontWeight: 700, fontSize: 15 }}>{project.projectName}</span>
          <span className="badge badge-available" style={{ marginLeft: 8 }}>{project.projectCode}</span>
        </div>
        <button className="btn btn-ghost btn-sm" onClick={onAddSubdivision}>+ Thêm phân khu</button>
      </div>
      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(3, 1fr)', gap: '0.75rem', marginBottom: '1rem' }}>
        {[
          { label: 'Vị trí', value: project.location ?? '—' },
          { label: 'Diện tích', value: project.totalArea ? `${project.totalArea} ha` : '—' },
          { label: 'Pháp lý', value: project.legalStatus ?? '—' },
        ].map(i => (
          <div key={i.label} style={{ background: 'var(--bg-tertiary)', borderRadius: 8, padding: '0.75rem' }}>
            <div style={{ fontSize: 11, color: 'var(--text-muted)', marginBottom: 4 }}>{i.label}</div>
            <div style={{ fontSize: 13, fontWeight: 600 }}>{i.value}</div>
          </div>
        ))}
      </div>
      <div style={{ fontWeight: 600, fontSize: 13, marginBottom: '0.75rem' }}>Phân khu ({project.subdivisions.length})</div>
      {project.subdivisions.length === 0 ? (
        <div style={{ textAlign: 'center', color: 'var(--text-muted)', padding: '1.5rem', fontSize: 13 }}>
          Chưa có phân khu. Nhấn &quot;+ Thêm phân khu&quot; để bắt đầu.
        </div>
      ) : (
        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(180px, 1fr))', gap: '0.75rem' }}>
          {project.subdivisions.map(s => (
            <div key={s.subdivisionId} style={{
              background: 'var(--bg-tertiary)', borderRadius: 10, padding: '1rem',
              border: '1px solid var(--border-color)', transition: 'border-color 0.15s'
            }}>
              <div style={{ fontWeight: 700, fontSize: 14, color: 'var(--accent-blue)', marginBottom: 4 }}>{s.subdivisionCode}</div>
              <div style={{ fontWeight: 600, fontSize: 13, marginBottom: 6 }}>{s.subdivisionName}</div>
              {s.totalUnits && <div style={{ fontSize: 12, color: 'var(--text-muted)' }}>{s.totalUnits} lô</div>}
              {s.description && <div style={{ fontSize: 11, color: 'var(--text-muted)', marginTop: 4 }}>{s.description}</div>}
            </div>
          ))}
        </div>
      )}
    </div>
  );
}

// ─── Main Page ─────────────────────────────────────────────────────────────────
export default function DuAnPage() {
  const [projects, setProjects] = useState<Project[]>([]);
  const [loading, setLoading] = useState(true);
  const [showCreate, setShowCreate] = useState(false);
  const [selectedProject, setSelectedProject] = useState<ProjectDetail | null>(null);
  const [loadingDetail, setLoadingDetail] = useState(false);
  const [showAddSub, setShowAddSub] = useState(false);

  const fetchProjects = useCallback(async () => {
    setLoading(true);
    try {
      const res = await projectsApi.list();
      setProjects(res.data?.data ?? []);
    } catch (e) { console.error(e); }
    finally { setLoading(false); }
  }, []);

  useEffect(() => { fetchProjects(); }, [fetchProjects]);

  const loadDetail = async (id: number) => {
    setLoadingDetail(true);
    try {
      const res = await projectsApi.detail(id);
      setSelectedProject(res.data?.data ?? null);
    } catch (e) { console.error(e); }
    finally { setLoadingDetail(false); }
  };

  const totalUnits = projects.reduce((s, p) => s + p.totalUnits, 0);
  const totalSubs  = projects.reduce((s, p) => s + p.subdivisionCount, 0);

  return (
    <>
      <div className="page-header">
        <div>
          <h1 style={{ fontSize: 18, fontWeight: 700 }}>🏗️ Quản lý Dự án</h1>
          <p style={{ fontSize: 12, color: 'var(--text-muted)' }}>
            {projects.length} dự án — {totalSubs} phân khu — {totalUnits} lô
          </p>
        </div>
        <button className="btn btn-accent btn-sm" id="btn-create-project" onClick={() => setShowCreate(true)}>
          + Tạo dự án
        </button>
      </div>

      <div className="page-body">
        {/* Project cards */}
        {loading ? (
          <div style={{ textAlign: 'center', padding: '3rem', color: 'var(--text-muted)' }}>Đang tải...</div>
        ) : projects.length === 0 ? (
          <div className="card" style={{ textAlign: 'center', padding: '3rem', color: 'var(--text-muted)' }}>
            <div style={{ fontSize: 48, marginBottom: 12 }}>🏗️</div>
            <div style={{ fontWeight: 600, marginBottom: 8 }}>Chưa có dự án</div>
            <div style={{ fontSize: 13 }}>Nhấn &ldquo;+ Tạo dự án&rdquo; để bắt đầu.</div>
          </div>
        ) : (
          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(300px, 1fr))', gap: '1rem' }}>
            {projects.map(p => (
              <div key={p.projectId}
                className="card"
                style={{
                  cursor: 'pointer',
                  border: selectedProject?.projectId === p.projectId ? '1px solid var(--accent-blue)' : '1px solid var(--border-color)',
                  transition: 'border-color 0.2s',
                }}
                onClick={() => loadDetail(p.projectId)}
              >
                <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', marginBottom: '0.75rem' }}>
                  <div>
                    <div style={{ fontWeight: 700, fontSize: 15 }}>{p.projectName}</div>
                    <div style={{ fontSize: 12, color: 'var(--text-muted)', marginTop: 2 }}>{p.location ?? '—'}</div>
                  </div>
                  <span className={`badge ${p.isActive ? 'badge-available' : 'badge-locked'}`}>
                    {p.projectCode}
                  </span>
                </div>
                <div style={{ display: 'flex', gap: '1.5rem' }}>
                  <div>
                    <div style={{ fontSize: 20, fontWeight: 800, color: 'var(--accent-blue)' }}>{p.subdivisionCount}</div>
                    <div style={{ fontSize: 11, color: 'var(--text-muted)' }}>Phân khu</div>
                  </div>
                  <div>
                    <div style={{ fontSize: 20, fontWeight: 800 }}>{p.totalUnits}</div>
                    <div style={{ fontSize: 11, color: 'var(--text-muted)' }}>Tổng lô</div>
                  </div>
                  <div style={{ marginLeft: 'auto', fontSize: 11, color: 'var(--text-muted)', alignSelf: 'flex-end' }}>
                    {new Date(p.createdAt).toLocaleDateString('vi-VN')}
                  </div>
                </div>
              </div>
            ))}
          </div>
        )}

        {/* Project detail */}
        {loadingDetail && (
          <div style={{ textAlign: 'center', padding: '2rem', color: 'var(--text-muted)' }}>Đang tải chi tiết...</div>
        )}
        {selectedProject && !loadingDetail && (
          <ProjectDetailPanel
            project={selectedProject}
            onAddSubdivision={() => setShowAddSub(true)}
          />
        )}
      </div>

      {showCreate && (
        <CreateProjectModal onClose={() => setShowCreate(false)} onCreated={fetchProjects} />
      )}
      {showAddSub && selectedProject && (
        <AddSubdivisionModal
          projectId={selectedProject.projectId}
          onClose={() => setShowAddSub(false)}
          onCreated={() => { loadDetail(selectedProject.projectId); fetchProjects(); }}
        />
      )}
    </>
  );
}
