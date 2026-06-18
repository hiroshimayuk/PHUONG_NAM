'use client';

import { useState, useEffect, useCallback } from 'react';
import { tasksApi, customersApi } from '@/lib/api';
import { useAuth } from '@/components/AuthProvider';

export default function TasksPage() {
  const { user } = useAuth();
  const [tasks, setTasks] = useState<any[]>([]);
  const [total, setTotal] = useState(0);
  const [page, setPage] = useState(1);
  const [loading, setLoading] = useState(false);
  
  const [isCompletedFilter, setIsCompletedFilter] = useState<string>(''); // '', 'true', 'false'
  
  // Modal states
  const [showModal, setShowModal] = useState(false);
  const [editingTask, setEditingTask] = useState<any>(null);
  
  // Form states
  const [title, setTitle] = useState('');
  const [description, setDescription] = useState('');
  const [dueDate, setDueDate] = useState('');
  const [relatedCustomerId, setRelatedCustomerId] = useState<number | ''>('');
  
  // Customers list for dropdown
  const [customers, setCustomers] = useState<any[]>([]);

  const fetchTasks = useCallback(async (p = 1) => {
    setLoading(true);
    try {
      const res = await tasksApi.list({ 
        page: p, 
        pageSize: 20, 
        isCompleted: isCompletedFilter === '' ? undefined : isCompletedFilter === 'true' 
      });
      setTasks(res.data?.data?.items || []);
      setTotal(res.data?.data?.totalCount || 0);
      setPage(p);
    } catch (e) {
      console.error(e);
    } finally {
      setLoading(false);
    }
  }, [isCompletedFilter]);

  const fetchCustomers = useCallback(async () => {
    try {
      const res = await customersApi.list({ pageSize: 100 });
      setCustomers(res.data?.data?.items || []);
    } catch (e) {
      console.error(e);
    }
  }, []);

  useEffect(() => {
    fetchTasks(1);
  }, [fetchTasks]);

  useEffect(() => {
    fetchCustomers();
  }, [fetchCustomers]);

  const handleOpenModal = (task?: any) => {
    if (task) {
      setEditingTask(task);
      setTitle(task.title);
      setDescription(task.description || '');
      setDueDate(task.dueDate ? new Date(task.dueDate).toISOString().slice(0, 16) : '');
      setRelatedCustomerId(task.relatedCustomerId || '');
    } else {
      setEditingTask(null);
      setTitle('');
      setDescription('');
      setDueDate('');
      setRelatedCustomerId('');
    }
    setShowModal(true);
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!title) return alert("Vui lòng nhập tiêu đề");

    const payload = {
      title,
      description: description || null,
      dueDate: dueDate ? new Date(dueDate).toISOString() : null,
      relatedCustomerId: relatedCustomerId ? Number(relatedCustomerId) : null,
      isCompleted: editingTask ? editingTask.isCompleted : false
    };

    try {
      if (editingTask) {
        await tasksApi.update(editingTask.taskId, payload);
      } else {
        await tasksApi.create(payload);
      }
      setShowModal(false);
      fetchTasks(page);
    } catch (error) {
      console.error(error);
      alert("Có lỗi xảy ra.");
    }
  };

  const handleToggleComplete = async (taskId: number) => {
    try {
      await tasksApi.toggleComplete(taskId);
      fetchTasks(page);
    } catch (error) {
      console.error(error);
    }
  };

  const handleDelete = async (taskId: number) => {
    if (!confirm("Bạn có chắc muốn xóa công việc này?")) return;
    try {
      await tasksApi.delete(taskId);
      fetchTasks(page);
    } catch (error) {
      console.error(error);
    }
  };

  return (
    <>
      <div className="page-header">
        <div>
          <h1 style={{ fontSize: 18, fontWeight: 700 }}>📅 Quản lý Công việc & Lịch hẹn</h1>
          <p style={{ fontSize: 12, color: 'var(--text-muted)' }}>
            Tổng {total} công việc
          </p>
        </div>
        <button className="btn btn-accent btn-sm" onClick={() => handleOpenModal()}>
          + Thêm Công việc
        </button>
      </div>

      <div className="page-body">
        <div className="filter-bar">
          <select className="form-input" style={{ width: 200 }} value={isCompletedFilter} onChange={e => setIsCompletedFilter(e.target.value)}>
            <option value="">Tất cả trạng thái</option>
            <option value="false">⏳ Đang xử lý / Chưa xong</option>
            <option value="true">✅ Đã hoàn thành</option>
          </select>
          <button className="btn btn-ghost btn-sm" onClick={() => fetchTasks(1)}>🔄 Làm mới</button>
        </div>

        <div className="table-wrapper">
          {loading ? (
            <div style={{ textAlign: 'center', padding: '3rem', color: 'var(--text-muted)' }}>Đang tải...</div>
          ) : tasks.length === 0 ? (
            <div style={{ textAlign: 'center', padding: '3rem', color: 'var(--text-muted)' }}>
              <div style={{ fontSize: 48, marginBottom: 12 }}>📋</div>
              <div style={{ fontWeight: 600, marginBottom: 8 }}>Chưa có công việc nào</div>
            </div>
          ) : (
            <table>
              <thead>
                <tr>
                  <th style={{ width: 50 }}>Xong</th>
                  <th>Tiêu đề</th>
                  <th>Mô tả</th>
                  <th>Hạn chót</th>
                  <th>Khách hàng</th>
                  {user?.role !== 'Sales' && <th>Sales Phụ trách</th>}
                  <th>Thao tác</th>
                </tr>
              </thead>
              <tbody>
                {tasks.map(t => (
                  <tr key={t.taskId} style={{ opacity: t.isCompleted ? 0.6 : 1 }}>
                    <td style={{ textAlign: 'center' }}>
                      <input 
                        type="checkbox" 
                        checked={t.isCompleted} 
                        onChange={() => handleToggleComplete(t.taskId)} 
                        style={{ transform: 'scale(1.2)', cursor: 'pointer' }}
                      />
                    </td>
                    <td style={{ fontWeight: 600, textDecoration: t.isCompleted ? 'line-through' : 'none' }}>
                      {t.title}
                    </td>
                    <td style={{ fontSize: 12, maxWidth: 200, whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis' }}>
                      {t.description || '—'}
                    </td>
                    <td style={{ fontSize: 12 }}>
                      {t.dueDate ? (
                        <span style={{ color: new Date(t.dueDate) < new Date() && !t.isCompleted ? 'var(--accent-red)' : 'inherit' }}>
                          {new Date(t.dueDate).toLocaleString('vi-VN')}
                        </span>
                      ) : '—'}
                    </td>
                    <td style={{ fontSize: 12 }}>
                      {t.relatedCustomerName ? (
                        <span style={{ color: 'var(--accent-blue)', fontWeight: 500 }}>{t.relatedCustomerName}</span>
                      ) : '—'}
                    </td>
                    {user?.role !== 'Sales' && <td style={{ fontSize: 12 }}>{t.assignedUserName}</td>}
                    <td>
                      <div className="flex gap-2">
                        <button className="btn btn-ghost btn-sm" style={{ fontSize: 11 }} onClick={() => handleOpenModal(t)}>Sửa</button>
                        <button className="btn btn-ghost btn-sm" style={{ fontSize: 11, color: 'var(--accent-red)' }} onClick={() => handleDelete(t.taskId)}>Xóa</button>
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </div>
      </div>

      {showModal && (
        <div className="modal-backdrop" onClick={() => setShowModal(false)}>
          <div className="modal" onClick={e => e.stopPropagation()} style={{ maxWidth: 500 }}>
            <div className="modal-header">
              <h2 style={{ fontSize: 16, fontWeight: 700 }}>
                {editingTask ? '✏️ Sửa Công việc' : '📝 Thêm Công việc mới'}
              </h2>
              <button className="modal-close" onClick={() => setShowModal(false)}>✕</button>
            </div>
            <form onSubmit={handleSubmit}>
              <div className="grid-1 gap-3" style={{ marginTop: '1rem' }}>
                <div>
                  <label className="form-label">Tiêu đề công việc <span style={{color:'red'}}>*</span></label>
                  <input required type="text" className="form-input" value={title} onChange={e => setTitle(e.target.value)} placeholder="Vd: Gọi nhắc khách đặt cọc" />
                </div>
                <div>
                  <label className="form-label">Mô tả chi tiết</label>
                  <textarea className="form-input" value={description} onChange={e => setDescription(e.target.value)} rows={3} placeholder="Ghi chú thêm về công việc này..." />
                </div>
                <div>
                  <label className="form-label">Hạn chót (Due Date)</label>
                  <input type="datetime-local" className="form-input" value={dueDate} onChange={e => setDueDate(e.target.value)} />
                </div>
                <div>
                  <label className="form-label">Khách hàng liên quan (Tùy chọn)</label>
                  <select className="form-input" value={relatedCustomerId} onChange={e => setRelatedCustomerId(e.target.value)}>
                    <option value="">-- Không có --</option>
                    {customers.map(c => (
                      <option key={c.customerId} value={c.customerId}>{c.fullName} - {c.phoneNumber}</option>
                    ))}
                  </select>
                </div>
              </div>
              <div className="modal-footer" style={{ marginTop: '1.5rem', display: 'flex', justifyContent: 'flex-end', gap: '0.5rem' }}>
                <button type="button" className="btn btn-ghost" onClick={() => setShowModal(false)}>Hủy</button>
                <button type="submit" className="btn btn-accent">{editingTask ? 'Lưu Thay đổi' : 'Tạo mới'}</button>
              </div>
            </form>
          </div>
        </div>
      )}
    </>
  );
}
