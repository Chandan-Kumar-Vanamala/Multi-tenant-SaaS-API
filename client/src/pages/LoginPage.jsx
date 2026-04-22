import { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext';

export default function LoginPage() {
  const [isRegister, setIsRegister] = useState(false);
  const [form, setForm] = useState({ email: '', password: '', firstName: '', lastName: '', organizationName: '' });
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);
  const { login, register } = useAuth();
  const navigate = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setLoading(true);
    try {
      if (isRegister) {
        await register(form);
      } else {
        await login(form.email, form.password);
      }
      navigate('/dashboard');
    } catch (err) {
      setError(err.response?.data?.error || 'An error occurred. Please try again.');
    } finally {
      setLoading(false);
    }
  };

  const update = (field) => (e) => setForm({ ...form, [field]: e.target.value });

  return (
    <div className="auth-page">
      <div className="auth-container">
        <div className="auth-card">
          <div className="auth-header">
            <div className="auth-logo">
              <div className="logo-icon large">S</div>
            </div>
            <h1>{isRegister ? 'Create Account' : 'Welcome Back'}</h1>
            <p>{isRegister ? 'Start managing your projects today' : 'Sign in to your SaaS Platform'}</p>
          </div>

          {error && <div className="alert alert-error">{error}</div>}

          <form onSubmit={handleSubmit} className="auth-form">
            {isRegister && (
              <>
                <div className="form-row">
                  <div className="form-group">
                    <label>First Name</label>
                    <input type="text" value={form.firstName} onChange={update('firstName')} required placeholder="John" />
                  </div>
                  <div className="form-group">
                    <label>Last Name</label>
                    <input type="text" value={form.lastName} onChange={update('lastName')} required placeholder="Doe" />
                  </div>
                </div>
                <div className="form-group">
                  <label>Organization Name</label>
                  <input type="text" value={form.organizationName} onChange={update('organizationName')} required placeholder="Acme Inc." />
                </div>
              </>
            )}

            <div className="form-group">
              <label>Email</label>
              <input type="email" value={form.email} onChange={update('email')} required placeholder="you@company.com" />
            </div>

            <div className="form-group">
              <label>Password</label>
              <input type="password" value={form.password} onChange={update('password')} required placeholder="••••••••" minLength={6} />
            </div>

            <button type="submit" className="btn btn-primary btn-full" disabled={loading}>
              {loading ? <span className="loading-spinner small"></span> : (isRegister ? 'Create Account' : 'Sign In')}
            </button>
          </form>

          <div className="auth-footer">
            <p>
              {isRegister ? 'Already have an account?' : "Don't have an account?"}
              <button onClick={() => { setIsRegister(!isRegister); setError(''); }} className="link-btn">
                {isRegister ? 'Sign In' : 'Create one'}
              </button>
            </p>
          </div>

          {!isRegister && (
            <div className="demo-credentials">
              <p className="demo-title">Demo Accounts:</p>
              <div className="demo-grid">
                <button className="demo-btn" onClick={() => setForm({ ...form, email: 'admin@acme.com', password: 'Admin123!' })}>
                  <span className="demo-role">Admin</span>
                  <span className="demo-email">admin@acme.com</span>
                </button>
                <button className="demo-btn" onClick={() => setForm({ ...form, email: 'user@acme.com', password: 'User123!' })}>
                  <span className="demo-role">User</span>
                  <span className="demo-email">user@acme.com</span>
                </button>
                <button className="demo-btn" onClick={() => setForm({ ...form, email: 'viewer@acme.com', password: 'View123!' })}>
                  <span className="demo-role">Viewer</span>
                  <span className="demo-email">viewer@acme.com</span>
                </button>
              </div>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
