import { useState, useEffect } from 'react';
import { orgAPI } from '../services/api';

export default function SettingsPage() {
  const [org, setOrg] = useState(null);
  const [name, setName] = useState('');
  const [saving, setSaving] = useState(false);
  const [saved, setSaved] = useState(false);

  useEffect(() => {
    orgAPI.get().then(res => { setOrg(res.data); setName(res.data.name); }).catch(console.error);
  }, []);

  const handleSave = async (e) => {
    e.preventDefault();
    setSaving(true);
    setSaved(false);
    try {
      const res = await orgAPI.update({ name });
      setOrg(res.data);
      setSaved(true);
      setTimeout(() => setSaved(false), 3000);
    } catch (err) {
      alert(err.response?.data?.error || 'Error saving');
    } finally {
      setSaving(false);
    }
  };

  return (
    <div className="page">
      <div className="page-header">
        <h1>Organization Settings</h1>
        <p className="page-subtitle">Manage your organization's configuration</p>
      </div>

      <div className="settings-grid">
        <div className="settings-card">
          <h3>General</h3>
          <form onSubmit={handleSave}>
            <div className="form-group">
              <label>Organization Name</label>
              <input type="text" value={name} onChange={e => setName(e.target.value)} required />
            </div>
            <div className="form-group">
              <label>Slug</label>
              <input type="text" value={org?.slug || ''} disabled className="input-disabled" />
              <span className="form-hint">URL-friendly identifier (read-only)</span>
            </div>
            <div className="form-group">
              <label>Created</label>
              <input type="text" value={org ? new Date(org.createdAt).toLocaleDateString() : ''} disabled className="input-disabled" />
            </div>
            <div className="settings-actions">
              <button type="submit" className="btn btn-primary" disabled={saving}>
                {saving ? 'Saving...' : saved ? '✓ Saved!' : 'Save Changes'}
              </button>
            </div>
          </form>
        </div>

        <div className="settings-card">
          <h3>Organization Stats</h3>
          <div className="settings-stats">
            <div className="settings-stat">
              <span className="settings-stat-value">{org?.userCount || 0}</span>
              <span className="settings-stat-label">Team Members</span>
            </div>
            <div className="settings-stat">
              <span className="settings-stat-value">{org?.projectCount || 0}</span>
              <span className="settings-stat-label">Projects</span>
            </div>
            <div className="settings-stat">
              <span className="settings-stat-value">{org?.isActive ? 'Active' : 'Inactive'}</span>
              <span className="settings-stat-label">Status</span>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
