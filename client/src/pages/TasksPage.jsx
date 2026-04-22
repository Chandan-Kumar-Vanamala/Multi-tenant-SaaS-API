import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { tasksAPI, projectsAPI, usersAPI } from '../services/api';
import { useAuth } from '../contexts/AuthContext';

export default function TasksPage() {
  const { projectId } = useParams();
  const navigate = useNavigate();
  const { isUser, isAdmin } = useAuth();
  const [project, setProject] = useState(null);
  const [tasks, setTasks] = useState([]);
  const [users, setUsers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);
  const [editTask, setEditTask] = useState(null);
  const [form, setForm] = useState({ title: '', description: '', priority: 'Medium', assignedToUserId: '', dueDate: '' });

  const fetchData = async () => {
    try {
      const [projRes, taskRes, userRes] = await Promise.all([
        projectsAPI.get(projectId),
        tasksAPI.list(projectId, 1, 100),
        usersAPI.list(1, 100),
      ]);
      setProject(projRes.data);
      setTasks(taskRes.data.items);
      setUsers(userRes.data.items);
    } catch { navigate('/projects'); }
    finally { setLoading(false); }
  };

  useEffect(() => { fetchData(); }, [projectId]);

  const handleSubmit = async (e) => {
    e.preventDefault();
    const payload = { ...form, assignedToUserId: form.assignedToUserId || null, dueDate: form.dueDate || null };
    try {
      if (editTask) {
        await tasksAPI.update(projectId, editTask.id, payload);
      } else {
        await tasksAPI.create(projectId, payload);
      }
      closeModal();
      fetchData();
    } catch (err) { alert(err.response?.data?.error || 'Error'); }
  };

  const handleStatusChange = async (task, newStatus) => {
    try {
      await tasksAPI.update(projectId, task.id, { status: newStatus });
      fetchData();
    } catch (err) { alert(err.response?.data?.error || 'Error'); }
  };

  const handleDelete = async (taskId) => {
    if (!confirm('Delete this task?')) return;
    try { await tasksAPI.delete(projectId, taskId); fetchData(); }
    catch (err) { alert(err.response?.data?.error || 'Error'); }
  };

  const closeModal = () => { setShowModal(false); setEditTask(null); setForm({ title: '', description: '', priority: 'Medium', assignedToUserId: '', dueDate: '' }); };
  const openEdit = (task) => { setEditTask(task); setForm({ title: task.title, description: task.description, priority: task.priority, assignedToUserId: task.assignedToUserId || '', dueDate: task.dueDate?.split('T')[0] || '' }); setShowModal(true); };

  const priorityColors = { Low: '#6b7280', Medium: '#f59e0b', High: '#f97316', Critical: '#ef4444' };
  const statusColumns = ['Todo', 'InProgress', 'InReview', 'Done'];
  const statusLabels = { Todo: 'To Do', InProgress: 'In Progress', InReview: 'In Review', Done: 'Done' };

  if (loading) return <div className="loading-screen"><div className="loading-spinner"></div></div>;

  return (
    <div className="page">
      <div className="page-header">
        <div>
          <button className="btn-back" onClick={() => navigate('/projects')}>← Projects</button>
          <h1>{project?.name}</h1>
          <p className="page-subtitle">{project?.description}</p>
        </div>
        {isUser && (
          <button className="btn btn-primary" onClick={() => { closeModal(); setShowModal(true); }}>+ New Task</button>
        )}
      </div>

      <div className="kanban-board">
        {statusColumns.map(status => (
          <div key={status} className="kanban-column">
            <div className="kanban-header">
              <h3>{statusLabels[status]}</h3>
              <span className="kanban-count">{tasks.filter(t => t.status === status).length}</span>
            </div>
            <div className="kanban-cards">
              {tasks.filter(t => t.status === status).map(task => (
                <div key={task.id} className="task-card">
                  <div className="task-card-top">
                    <span className="priority-dot" style={{ background: priorityColors[task.priority] }} title={task.priority}></span>
                    <h4>{task.title}</h4>
                  </div>
                  {task.description && <p className="task-desc">{task.description}</p>}
                  <div className="task-meta">
                    {task.assignedToUserName && <span className="assignee">👤 {task.assignedToUserName}</span>}
                    {task.dueDate && <span className={`due-date ${new Date(task.dueDate) < new Date() && task.status !== 'Done' ? 'overdue' : ''}`}>📅 {new Date(task.dueDate).toLocaleDateString()}</span>}
                  </div>
                  {isUser && (
                    <div className="task-actions">
                      <select className="status-select" value={task.status} onChange={e => handleStatusChange(task, e.target.value)}>
                        {statusColumns.map(s => <option key={s} value={s}>{statusLabels[s]}</option>)}
                      </select>
                      <button className="btn-icon small" onClick={() => openEdit(task)}>✏️</button>
                      {isAdmin && <button className="btn-icon small danger" onClick={() => handleDelete(task.id)}>🗑️</button>}
                    </div>
                  )}
                </div>
              ))}
            </div>
          </div>
        ))}
      </div>

      {showModal && (
        <div className="modal-overlay" onClick={closeModal}>
          <div className="modal" onClick={e => e.stopPropagation()}>
            <h2>{editTask ? 'Edit Task' : 'New Task'}</h2>
            <form onSubmit={handleSubmit}>
              <div className="form-group">
                <label>Title</label>
                <input type="text" value={form.title} onChange={e => setForm({ ...form, title: e.target.value })} required />
              </div>
              <div className="form-group">
                <label>Description</label>
                <textarea value={form.description} onChange={e => setForm({ ...form, description: e.target.value })} rows={3} />
              </div>
              <div className="form-row">
                <div className="form-group">
                  <label>Priority</label>
                  <select value={form.priority} onChange={e => setForm({ ...form, priority: e.target.value })}>
                    <option>Low</option><option>Medium</option><option>High</option><option>Critical</option>
                  </select>
                </div>
                <div className="form-group">
                  <label>Due Date</label>
                  <input type="date" value={form.dueDate} onChange={e => setForm({ ...form, dueDate: e.target.value })} />
                </div>
              </div>
              <div className="form-group">
                <label>Assign To</label>
                <select value={form.assignedToUserId} onChange={e => setForm({ ...form, assignedToUserId: e.target.value })}>
                  <option value="">Unassigned</option>
                  {users.map(u => <option key={u.id} value={u.id}>{u.firstName} {u.lastName}</option>)}
                </select>
              </div>
              <div className="modal-actions">
                <button type="button" className="btn btn-secondary" onClick={closeModal}>Cancel</button>
                <button type="submit" className="btn btn-primary">{editTask ? 'Update' : 'Create'}</button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
