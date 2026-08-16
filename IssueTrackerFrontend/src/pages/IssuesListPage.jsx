import { useEffect, useState, useCallback } from 'react';
import { Link } from 'react-router-dom';
import { getIssues, changeIssueStatus } from '../api/issuesApi';
import { StatusBadge, PriorityBadge } from '../components/Badges';
import { useAuth } from '../context/AuthContext';

const STATUSES = ['Open', 'Pending', 'InProgress', 'Resolved', 'Closed'];
const PRIORITIES = ['Low', 'Medium', 'High', 'Critical'];
const PAGE_SIZE = 10;

const getInitials = (name) => {
  if (!name) return '?';
  const parts = name.trim().split(/\s+/);
  if (parts.length === 1) return parts[0].substring(0, 2);
  return (parts[0][0] + parts[parts.length - 1][0]).substring(0, 2);
};

export default function IssuesListPage() {
  const { canManageWorkflow } = useAuth();
  const [issues, setIssues] = useState([]);
  const [totalPages, setTotalPages] = useState(1);
  const [page, setPage] = useState(1);
  const [status, setStatus] = useState('');
  const [priority, setPriority] = useState('');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [viewMode, setViewMode] = useState('list'); // 'list' or 'kanban'

  // Drag and drop states
  const [draggedIssueId, setDraggedIssueId] = useState(null);
  const [dragOverColumn, setDragOverColumn] = useState(null);

  const fetchIssues = useCallback(async () => {
    setLoading(true);
    setError('');
    try {
      const isKanban = viewMode === 'kanban';
      const params = { 
        page: isKanban ? 1 : page, 
        pageSize: isKanban ? 100 : PAGE_SIZE 
      };
      if (status) params.status = status;
      if (priority) params.priority = priority;
      
      const response = await getIssues(params);
      setIssues(response.data.items);
      setTotalPages(response.data.totalPages || 1);
    } catch (err) {
      setError('Could not load issues. Is the API running?');
    } finally {
      setLoading(false);
    }
  }, [page, status, priority, viewMode]);

  useEffect(() => {
    fetchIssues();
  }, [fetchIssues]);

  // Drag and Drop Handlers
  const handleDragStart = (e, id) => {
    e.dataTransfer.setData('text/plain', id);
    setDraggedIssueId(id);
    e.dataTransfer.effectAllowed = 'move';
  };

  const handleDragEnd = () => {
    setDraggedIssueId(null);
    setDragOverColumn(null);
  };

  const handleDragOver = (e, columnStatus) => {
    e.preventDefault();
    if (!canManageWorkflow) return;
    setDragOverColumn(columnStatus);
  };

  const handleDragLeave = () => {
    setDragOverColumn(null);
  };

  const handleDrop = async (e, targetStatus) => {
    e.preventDefault();
    setDragOverColumn(null);
    if (!canManageWorkflow) return;

    const issueIdStr = e.dataTransfer.getData('text/plain') || draggedIssueId;
    if (!issueIdStr) return;
    const id = parseInt(issueIdStr, 10);

    const issue = issues.find((i) => i.id === id);
    if (!issue) return;
    if (issue.status === targetStatus) return;

    // Optimistically update UI
    const originalIssues = [...issues];
    setIssues((prev) =>
      prev.map((i) => (i.id === id ? { ...i, status: targetStatus } : i))
    );

    try {
      await changeIssueStatus(id, targetStatus);
    } catch (err) {
      // Revert on error
      setIssues(originalIssues);
      alert(err.response?.data?.message || 'Failed to update issue status.');
    }
  };

  return (
    <div className="container">
      <div className="page-header">
        <h1>Issues</h1>
        <Link to="/issues/new" className="btn btn-primary">+ New issue</Link>
      </div>

      <div className="filters-bar" style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', width: '100%' }}>
        <div style={{ display: 'flex', gap: 10 }}>
          <select className="form-control" style={{ width: 180 }} value={status} onChange={(e) => { setStatus(e.target.value); setPage(1); }}>
            <option value="">All statuses</option>
            {STATUSES.map((s) => <option key={s} value={s}>{s}</option>)}
          </select>
          <select className="form-control" style={{ width: 180 }} value={priority} onChange={(e) => { setPriority(e.target.value); setPage(1); }}>
            <option value="">All priorities</option>
            {PRIORITIES.map((p) => <option key={p} value={p}>{p}</option>)}
          </select>
        </div>

        <div className="view-toggle">
          <button 
            className={`view-toggle-btn ${viewMode === 'list' ? 'active' : ''}`}
            onClick={() => setViewMode('list')}
          >
            List View
          </button>
          <button 
            className={`view-toggle-btn ${viewMode === 'kanban' ? 'active' : ''}`}
            onClick={() => setViewMode('kanban')}
          >
            Kanban Board
          </button>
        </div>
      </div>

      {loading && <p className="loading-text">Loading issues...</p>}
      {error && <p className="error-text">{error}</p>}

      {!loading && !error && issues.length === 0 && (
        <div className="empty-state">
          <p>No issues match these filters yet.</p>
        </div>
      )}

      {/* List View Rendering */}
      {viewMode === 'list' && !loading && issues.map((issue) => (
        <Link to={`/issues/${issue.id}`} key={issue.id} className="issue-row">
          <div className="issue-row-top">
            <span className="issue-row-title">{issue.title}</span>
            <StatusBadge status={issue.status} />
            <PriorityBadge priority={issue.priority} />
          </div>
          <div className="issue-row-meta">
            Reported by {issue.reporterUsername}
            {issue.assigneeUsername && ` · Assigned to ${issue.assigneeUsername}`}
            {' · '}{issue.commentCount} comment{issue.commentCount === 1 ? '' : 's'}
          </div>
        </Link>
      ))}

      {/* Kanban Board View Rendering */}
      {viewMode === 'kanban' && !loading && !error && (
        <div className="kanban-board">
          {STATUSES.map((colStatus) => {
            const columnIssues = issues.filter(
              (i) => i.status.toLowerCase() === colStatus.toLowerCase()
            );
            const isOver = dragOverColumn === colStatus;

            return (
              <div 
                key={colStatus} 
                className={`kanban-column ${isOver ? 'drag-over' : ''}`}
                onDragOver={(e) => handleDragOver(e, colStatus)}
                onDragLeave={handleDragLeave}
                onDrop={(e) => handleDrop(e, colStatus)}
              >
                <div className="kanban-column-header">
                  <span>{colStatus}</span>
                  <span className="kanban-column-count">{columnIssues.length}</span>
                </div>

                <div className="kanban-cards">
                  {columnIssues.map((issue) => (
                    <div
                      key={issue.id}
                      draggable={canManageWorkflow}
                      onDragStart={(e) => handleDragStart(e, issue.id)}
                      onDragEnd={handleDragEnd}
                      className={`kanban-card ${draggedIssueId === issue.id ? 'dragging' : ''}`}
                    >
                      <Link to={`/issues/${issue.id}`} className="kanban-card-title">
                        {issue.title}
                      </Link>

                      <div className="kanban-card-badges">
                        <PriorityBadge priority={issue.priority} />
                      </div>

                      <div className="kanban-card-footer">
                        <span className="kanban-card-reporter" title={`Reported by ${issue.reporterUsername}`}>
                          By {issue.reporterUsername}
                        </span>

                        {issue.assigneeUsername ? (
                          <div 
                            className="avatar-badge" 
                            title={`Assigned to ${issue.assigneeUsername}`}
                          >
                            {getInitials(issue.assigneeUsername)}
                          </div>
                        ) : (
                          <div 
                            className="avatar-badge" 
                            style={{ background: '#DCE2EC', color: '#94A3B8' }}
                            title="Unassigned"
                          >
                            --
                          </div>
                        )}
                      </div>
                    </div>
                  ))}

                  {columnIssues.length === 0 && (
                    <div style={{ textAlign: 'center', padding: '20px 10px', color: 'var(--text-muted)', fontSize: '11px' }}>
                      No issues
                    </div>
                  )}
                </div>
              </div>
            );
          })}
        </div>
      )}

      {/* Pagination (List View only) */}
      {viewMode === 'list' && !loading && totalPages > 1 && (
        <div className="pagination">
          <button className="btn btn-secondary" disabled={page <= 1} onClick={() => setPage((p) => p - 1)}>Previous</button>
          <span>Page {page} of {totalPages}</span>
          <button className="btn btn-secondary" disabled={page >= totalPages} onClick={() => setPage((p) => p + 1)}>Next</button>
        </div>
      )}
    </div>
  );
}
