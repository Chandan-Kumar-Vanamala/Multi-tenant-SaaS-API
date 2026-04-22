import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { projectsAPI } from '../services/api';
import { useAuth } from '../contexts/AuthContext';

export default function ProjectsPage() {
  const [projects, setProjects] = useState([]);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);
  const [editProject, setEditProject] = useState(null);
  const [form, setForm] = useState({ name: '', description: '' });
  const { isAdmin, isUser } = useAuth();
  const navigate = useNavigate();

  const fetchProjects = () => {
    projectsAPI.list().then(res => setProjects(res.data.items)).catch(console.error).finally(() => setLoading(false));
  };

  useEffect(() => { fetchProjects(); }, []);

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      if (editProject) {
        await projectsAPI.update(editProject.id, form);
      } else {
        await projectsAPI.create(form);
      }
      setShowModal(false);
      setEditProject(null);
      setForm({ name: '', description: '' });
      fetchProjects();
    } catch (err) {
      alert(err.response?.data?.error || 'Error saving project');
    }
  };

  const handleDelete = async (id) => {
    if (!confirm('Delete this project and all its tasks?')) return;
    try {
      await projectsAPI.delete(id);
      fetchProjects();
    } catch (err) {
      alert(err.response?.data?.error || 'Error deleting project');
    }
  };

  const openEdit = (project) => {
    setEditProject(project);
    setForm({ name: project.name, description: project.description });
    setShowModal(true);
  };

  const statusColors = { Active: '#10b981', Completed: '#6366f1', Archived: '#6b7280' };

  if (loading) return <div className="loading-screen"><div className="loading-spinner"></div></div>;

  return (
    <div className="page">
      <div className="page-header">
        <div>
          <h1>Projects</h1>
          <p className="page-subtitle">{projects.length} project{projects.length !== 1 ? 's' : ''} in your organization</p>
        </div>
        {isUser && (
          <button className="btn btn-primary" onClick={() => { setEditProject(null); setForm({ name: '', description: '' }); setShowModal(true); }}>
            + New Project
          </button>
        )}
      </div>

      {projects.length === 0 ? (
        <div className="empty-state">
          <span className="empty-icon">📁</span>
          <h3>No projects yet</h3>
          <p>Create your first project to get started</p>
        </div>
      ) : (
        <div className="projects-grid">
          {projects.map(project => (
            <div key={project.id} className="project-card" onClick={() => navigate(`/projects/${project.id}/tasks`)}>
              <div className="project-card-header">
                <h3>{project.name}</h3>
                <span className="status-badge" style={{ background: statusColors[project.status] || '#6b7280' }}>
                  {project.status}
                </span>
              </div>
              <p className="project-desc">{project.description || 'No description'}</p>
              <div className="project-card-footer">
                <span className="task-count">{project.taskCount} task{project.taskCount !== 1 ? 's' : ''}</span>
                <span className="project-date">{new Date(project.createdAt).toLocaleDateString()}</span>
              </div>
              {isUser && (
                <div className="project-actions" onClick={(e) => e.stopPropagation()}>
                  <button className="btn-icon" onClick={() => openEdit(project)} title="Edit">✏️</button>
                  {isAdmin && <button className="btn-icon danger" onClick={() => handleDelete(project.id)} title="Delete">🗑️</button>}
                </div>
              )}
            </div>
          ))}
        </div>
      )}

      {showModal && (
        <div className="modal-overlay" onClick={() => setShowModal(false)}>
          <div className="modal" onClick={e => e.stopPropagation()}>
            <h2>{editProject ? 'Edit Project' : 'New Project'}</h2>
            <form onSubmit={handleSubmit}>
              <div className="form-group">
                <label>Project Name</label>
                <input type="text" value={form.name} onChange={e => setForm({ ...form, name: e.target.value })} required placeholder="My Awesome Project" />
              </div>
              <div className="form-group">
                <label>Description</label>
                <textarea value={form.description} onChange={e => setForm({ ...form, description: e.target.value })} placeholder="Describe your project..." rows={3} />
              </div>
              <div className="modal-actions">
                <button type="button" className="btn btn-secondary" onClick={() => setShowModal(false)}>Cancel</button>
                <button type="submit" className="btn btn-primary">{editProject ? 'Update' : 'Create'}</button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
