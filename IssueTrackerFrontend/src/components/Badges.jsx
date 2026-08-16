const STATUS_STYLES = {
  Open: { bg: 'var(--status-open-bg)', text: 'var(--status-open-text)' },
  InProgress: { bg: 'var(--status-inprogress-bg)', text: 'var(--status-inprogress-text)' },
  Resolved: { bg: 'var(--status-resolved-bg)', text: 'var(--status-resolved-text)' },
  Closed: { bg: 'var(--status-closed-bg)', text: 'var(--status-closed-text)' },
  Pending: { bg: 'var(--status-pending-bg)', text: 'var(--status-pending-text)' }
};

const PRIORITY_STYLES = {
  Low: { bg: 'var(--priority-low-bg)', text: 'var(--priority-low-text)' },
  Medium: { bg: 'var(--priority-medium-bg)', text: 'var(--priority-medium-text)' },
  High: { bg: 'var(--priority-high-bg)', text: 'var(--priority-high-text)' },
  Critical: { bg: 'var(--priority-critical-bg)', text: 'var(--priority-critical-text)' }
};

export function StatusBadge({ status }) {
  const style = STATUS_STYLES[status] || STATUS_STYLES.Open;
  return (
    <span className="badge" style={{ background: style.bg, color: style.text }}>
      {status}
    </span>
  );
}

export function PriorityBadge({ priority }) {
  const style = PRIORITY_STYLES[priority] || PRIORITY_STYLES.Medium;
  return (
    <span className="badge" style={{ background: style.bg, color: style.text }}>
      {priority}
    </span>
  );
}
