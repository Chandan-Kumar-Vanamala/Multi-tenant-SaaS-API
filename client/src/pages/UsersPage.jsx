import { useState, useEffect } from 'react';
import { usersAPI } from '../services/api';
import { useAuth } from '../contexts/AuthContext';

export default function UsersPage() {
  const [users, setUsers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);
  const [editUser, setEditUser] = useState(null);
  const [form, setForm] = useState({ email: '', password: '', firstName: '', lastName: '', role: 'User' });
  const { user: currentUser } = useAuth();

  const fetchUsers = () => {
    usersAPI.list().then(res => setUsers(res.data.items)).catch(console.error).finally(() => setLoading(false));
  };

  useEffect(() => { fetchUsers(); }, []);

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      if (editUser) {
        await usersAPI.update(editUser.id, { firstName: form.firstName, lastName: form.lastName, role: form.role, isActive: form.isActive });
      } else {
        await usersAPI.create(form);
      }
      setShowModal(false);
      setEditUser(null);
      setForm({ email: '', password: '', firstName: '', lastName: '', role: 'User' });
      fetchUsers();
    } catch (err) {
      alert(err.response?.data?.error || 'Error saving user');
    }
  };

  const handleDelete = async (id) => {
    if (!confirm('Remove this user from your organization?')) return;
    try { await usersAPI.delete(id); fetchUsers(); }
    catch (err) { alert(err.response?.data?.error || 'Error'); }
  };

  const openEdit = (user) => {
    setEditUser(user);
    setForm({ firstName: user.firstName, lastName: user.lastName, role: user.role, isActive: user.isActive });
    setShowModal(true);
  };

  const roleColors = { Admin: '#6366f1', User: '#10b981', Viewer: '#6b7280' };

  if (loading) return <div className="loading-screen"><div className="loading-spinner"></div></div>;

  return (
    <div className="page">
      <div className="page-header">
        <div>
          <h1>Team Members</h1>
          <p className="page-subtitle">{users.length} member{users.length !== 1 ? 's' : ''} in your organization</p>
        </div>
        <button className="btn btn-primary" onClick={() => { setEditUser(null); setForm({ email: '', password: '', firstName: '', lastName: '', role: 'User' }); setShowModal(true); }}>
          + Invite Member
        </button>
      </div>

      <div className="table-container">
        <table className="data-table">
          <thead>
            <tr><th>Name</th><th>Email</th><th>Role</th><th>Status</th><th>Joined</th><th>Actions</th></tr>
          </thead>
          <tbody>
            {users.map(user => (
              <tr key={user.id}>
                <td>
                  <div className="user-cell">
                    <div className="user-avatar small">{user.firstName[0]}{user.lastName[0]}</div>
                    <span>{user.firstName} {user.lastName}</span>
                  </div>
                </td>
                <td>{user.email}</td>
                <td><span className="role-badge" style={{ background: roleColors[user.role] }}>{user.role}</span></td>
                <td><span className={`status-dot ${user.isActive ? 'active' : 'inactive'}`}>{user.isActive ? 'Active' : 'Inactive'}</span></td>
                <td>{new Date(user.createdAt).toLocaleDateString()}</td>
                <td>
                  <div className="table-actions">
                    <button className="btn-icon small" onClick={() => openEdit(user)} title="Edit">✏️</button>
                    {user.id !== currentUser.id && (
                      <button className="btn-icon small danger" onClick={() => handleDelete(user.id)} title="Remove">🗑️</button>
                    )}
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {showModal && (
        <div className="modal-overlay" onClick={() => setShowModal(false)}>
          <div className="modal" onClick={e => e.stopPropagation()}>
            <h2>{editUser ? 'Edit Member' : 'Invite Member'}</h2>
            <form onSubmit={handleSubmit}>
              {!editUser && (
                <>
                  <div className="form-group">
                    <label>Email</label>
                    <input type="email" value={form.email} onChange={e => setForm({ ...form, email: e.target.value })} required />
                  </div>
                  <div className="form-group">
                    <label>Password</label>
                    <input type="password" value={form.password} onChange={e => setForm({ ...form, password: e.target.value })} required minLength={6} />
                  </div>
                </>
              )}
              <div className="form-row">
                <div className="form-group">
                  <label>First Name</label>
                  <input type="text" value={form.firstName} onChange={e => setForm({ ...form, firstName: e.target.value })} required />
                </div>
                <div className="form-group">
                  <label>Last Name</label>
                  <input type="text" value={form.lastName} onChange={e => setForm({ ...form, lastName: e.target.value })} required />
                </div>
              </div>
              <div className="form-group">
                <label>Role</label>
                <select value={form.role} onChange={e => setForm({ ...form, role: e.target.value })}>
                  <option value="Admin">Admin</option>
                  <option value="User">User</option>
                  <option value="Viewer">Viewer</option>
                </select>
              </div>
              <div className="modal-actions">
                <button type="button" className="btn btn-secondary" onClick={() => setShowModal(false)}>Cancel</button>
                <button type="submit" className="btn btn-primary">{editUser ? 'Update' : 'Invite'}</button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
