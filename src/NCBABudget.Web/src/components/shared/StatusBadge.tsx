import { Badge } from '@fluentui/react-components'

const STATUS_MAP: Record<string, { color: 'brand' | 'danger' | 'warning' | 'success' | 'informative' | 'important' | 'severe'; label: string }> = {
  // Cycle statuses
  Draft:       { color: 'informative', label: 'Draft' },
  Active:      { color: 'brand',       label: 'Active' },
  Published:   { color: 'success',     label: 'Published' },
  Closed:      { color: 'important',   label: 'Closed' },
  Archived:    { color: 'important',   label: 'Archived' },
  // Finance statuses
  Pending:     { color: 'warning',     label: 'Pending' },
  Validated:   { color: 'success',     label: 'Validated' },
  Queried:     { color: 'severe',      label: 'Queried' },
  Rejected:    { color: 'danger',      label: 'Rejected' },
  // Stage statuses
  Open:        { color: 'brand',       label: 'Open' },
  InProgress:  { color: 'warning',     label: 'In Progress' },
  Complete:    { color: 'success',     label: 'Complete' },
  Skipped:     { color: 'important',   label: 'Skipped' },
  // Submission
  NotStarted:  { color: 'informative', label: 'Not Started' },
  Submitted:   { color: 'brand',       label: 'Submitted' },
  Attested:    { color: 'success',     label: 'Attested' },
  // Proposals
  Must:        { color: 'danger',      label: 'Must' },
  Should:      { color: 'warning',     label: 'Should' },
  Could:       { color: 'informative', label: 'Could' },
  // Appeals
  Approved:    { color: 'success',     label: 'Approved' },
  UnderReview: { color: 'warning',     label: 'Under Review' },
}

interface StatusBadgeProps {
  status: string
  size?: 'small' | 'medium' | 'large'
}

export function StatusBadge({ status, size = 'medium' }: StatusBadgeProps) {
  const mapping = STATUS_MAP[status] ?? { color: 'informative' as const, label: status }
  return (
    <Badge appearance="filled" color={mapping.color} size={size}>
      {mapping.label}
    </Badge>
  )
}
