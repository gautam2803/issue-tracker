import { useEffect, useState, useCallback } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { getIssue, getComments, addComment, changeIssueStatus, deleteIssue } from '../api/issuesApi';
import { StatusBadge, PriorityBadge } from '../components/Badges';
import { useAuth } from '../context/AuthContext';

const STATUSES = ['Open', 'Pending', 'InProgress', 'Resolved', 'Closed'];

export default function IssueDetailPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const { canManageWorkflow, isAdmin } = useAuth();

  const [issue, setIssue] = useState(null);
  const [comments, setComments] = useState([]);
  const [newComment, setNewComment] = useState('');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [actionError, setActionError] = useState('');
  const [posting, setPosting] = useState(false);

  const fetchAll = useCallback(async () => {
    setLoading(true);
    setError('');
    try {
      const [issueRes, commentsRes] = await Promise.all([getIssue(id), getComments(id)]);
      setIssue(issueRes.data);
      setComments(commentsRes.data);
    } catch (err) {
      setError('Could not load this issue. It may not exist.');
    } finally {
      setLoading(false);
    }
  }, [id]);

  useEffect(() => {
    fetchAll();
  }, [fetchAll]);

  const handleStatusChange = async (e) => {
    setActionError('');
    try {
      const updated = await changeIssueStatus(id, e.target.value);
      setIssue(updated.data);
    } catch (err) {
      setActionError(err.response?.data?.message || 'Could not change status.');
    }
  };

  const handleAddComment = async (e) => {
    e.preventDefault();
    if (!newComment.trim()) return;
    setPosting(true);
    setActionError('');
    try {
      const response = await addComment(id, newComment.trim());
      setComments((prev) => [...prev, response.data]);
      setNewComment('');
    } catch (err) {
      setActionError(err.response?.data?.message || 'Could not post comment.');
    } finally {
      setPosting(false);
    }
  };

  const handleDelete = async () => {
    if (!window.confirm('Delete this issue permanently? This cannot be undone.')) return;
    try {
      await deleteIssue(id);
      navigate('/');
    } catch (err) {
      setActionError(err.response?.data?.message || 'Could not delete this issue.');
    }
  };

  if (loading) return <div className="container"><p className="loading-text">Loading...</p></div>;
  if (error) return <div className="container"><p className="error-text">{error}</p></div>;
  if (!issue) return null;

  return (
    <div className="container" style={{ maxWidth: 700 }}>
      <div className="issue-detail-header">
        <h1 className="issue-detail-title">{issue.title}</h1>
        <div style={{ display: 'flex', gap: 8, marginBottom: 6 }}>
          <StatusBadge status={issue.status} />
          <PriorityBadge priority={issue.priority} />
        </div>
        <div className="issue-detail-meta">
          Reported by {issue.reporterUsername}
          {issue.assigneeUsername && ` · Assigned to ${issue.assigneeUsername}`}
          {' · '}Created {new Date(issue.createdAt).toLocaleDateString()}
          {issue.updatedAt && ` · Updated ${new Date(issue.updatedAt).toLocaleDateString()}`}
        </div>
      </div>

      {actionError && <div className="error-banner">{actionError}</div>}

      {(canManageWorkflow || isAdmin) && (
        <div className="action-bar">
          {canManageWorkflow && (
            <select className="form-control" style={{ width: 160 }} value={issue.status} onChange={handleStatusChange}>
              {STATUSES.map((s) => <option key={s} value={s}>{s}</option>)}
            </select>
          )}
          {isAdmin && (
            <button className="btn btn-danger" onClick={handleDelete}>Delete issue</button>
          )}
        </div>
      )}

      <div className="issue-detail-section">
        <h3>Description</h3>
        <p style={{ whiteSpace: 'pre-wrap' }}>{issue.description}</p>
      </div>

      <div className="issue-detail-section">
        <h3>Comments ({comments.length})</h3>
        {comments.length === 0 && <p style={{ color: 'var(--text-muted)', fontSize: 13 }}>No comments yet.</p>}
        {comments.map((c) => (
          <div className="comment" key={c.id}>
            <div className="comment-meta">
              <span className="comment-author">{c.username}</span> · {new Date(c.createdAt).toLocaleString()}
            </div>
            <div>{c.content}</div>
          </div>
        ))}

        <form onSubmit={handleAddComment} style={{ marginTop: 16 }}>
          <div className="form-group">
            <textarea
              className="form-control"
              rows={3}
              placeholder="Add a comment..."
              value={newComment}
              onChange={(e) => setNewComment(e.target.value)}
              maxLength={2000}
            />
          </div>
          <button className="btn btn-primary" type="submit" disabled={posting || !newComment.trim()}>
            {posting ? 'Posting...' : 'Post comment'}
          </button>
        </form>
      </div>
    </div>
  );
}
