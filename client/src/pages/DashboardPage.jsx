import { useState, useEffect } from 'react';
import { dashboardAPI } from '../services/api';

export default function DashboardPage() {
  const [stats, setStats] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    dashboardAPI.getStats()
      .then(res => setStats(res.data))
      .catch(console.error)
      .finally(() => setLoading(false));
  }, []);

  if (loading) return <div className="loading-screen"><div className="loading-spinner"></div></div>;

  const statCards = [
    { label: 'Total Projects', value: stats?.totalProjects || 0, icon: '📁', color: '#6366f1' },
    { label: 'Active Projects', value: stats?.activeProjects || 0, icon: '🚀', color: '#10b981' },
    { label: 'Total Tasks', value: stats?.totalTasks || 0, icon: '📋', color: '#f59e0b' },
    { label: 'Completed Tasks', value: stats?.completedTasks || 0, icon: '✅', color: '#06b6d4' },
    { label: 'Team Members', value: stats?.totalUsers || 0, icon: '👥', color: '#8b5cf6' },
    { label: 'Overdue Tasks', value: stats?.overdueTasks || 0, icon: '⚠️', color: '#ef4444' },
  ];

  const maxStatusCount = Math.max(...(stats?.tasksByStatus?.map(s => s.count) || [1]));
  const maxPriorityCount = Math.max(...(stats?.tasksByPriority?.map(s => s.count) || [1]));

  return (
    <div className="page">
      <div className="page-header">
        <h1>Dashboard</h1>
        <p className="page-subtitle">Overview of your organization's activity</p>
      </div>

      <div className="stats-grid">
        {statCards.map(card => (
          <div key={card.label} className="stat-card" style={{ '--accent': card.color }}>
            <div className="stat-icon">{card.icon}</div>
            <div className="stat-info">
              <span className="stat-value">{card.value}</span>
              <span className="stat-label">{card.label}</span>
            </div>
          </div>
        ))}
      </div>

      <div className="charts-grid">
        <div className="chart-card">
          <h3>Tasks by Status</h3>
          <div className="bar-chart">
            {stats?.tasksByStatus?.map(item => (
              <div key={item.status} className="bar-item">
                <span className="bar-label">{item.status}</span>
                <div className="bar-track">
                  <div className="bar-fill" style={{ width: `${(item.count / maxStatusCount) * 100}%` }}></div>
                </div>
                <span className="bar-value">{item.count}</span>
              </div>
            ))}
            {(!stats?.tasksByStatus || stats.tasksByStatus.length === 0) && (
              <p className="empty-text">No tasks yet</p>
            )}
          </div>
        </div>

        <div className="chart-card">
          <h3>Tasks by Priority</h3>
          <div className="bar-chart">
            {stats?.tasksByPriority?.map(item => (
              <div key={item.priority} className="bar-item">
                <span className="bar-label">{item.priority}</span>
                <div className="bar-track">
                  <div className="bar-fill priority" style={{ width: `${(item.count / maxPriorityCount) * 100}%` }}></div>
                </div>
                <span className="bar-value">{item.count}</span>
              </div>
            ))}
            {(!stats?.tasksByPriority || stats.tasksByPriority.length === 0) && (
              <p className="empty-text">No tasks yet</p>
            )}
          </div>
        </div>
      </div>
    </div>
  );
}
