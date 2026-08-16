import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { createIssue } from '../api/issuesApi';

export default function CreateIssuePage() {
  const [title, setTitle] = useState('');
  const [description, setDescription] = useState('');
  const [priority, setPriority] = useState('Medium');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);
  const navigate = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setLoading(true);
    try {
      const response = await createIssue({ title, description, priority });
      navigate(`/issues/${response.data.id}`);
    } catch (err) {
      setError(err.response?.data?.message || 'Could not create the issue.');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="container" style={{ maxWidth: 600 }}>
      <h1 style={{ fontSize: 20, color: 'var(--navy)' }}>New issue</h1>
      {error && <div className="error-banner">{error}</div>}
      <form onSubmit={handleSubmit}>
        <div className="form-group">
          <label>Title</label>
          <input className="form-control" value={title} onChange={(e) => setTitle(e.target.value)} required maxLength={200} autoFocus />
        </div>
        <div className="form-group">
          <label>Description</label>
          <textarea className="form-control" rows={6} value={description} onChange={(e) => setDescription(e.target.value)} required maxLength={4000} />
        </div>
        <div className="form-group">
          <label>Priority</label>
          <select className="form-control" value={priority} onChange={(e) => setPriority(e.target.value)}>
            <option value="Low">Low</option>
            <option value="Medium">Medium</option>
            <option value="High">High</option>
            <option value="Critical">Critical</option>
          </select>
        </div>
        <button className="btn btn-primary" type="submit" disabled={loading}>
          {loading ? 'Creating...' : 'Create issue'}
        </button>
      </form>
    </div>
  );
}
