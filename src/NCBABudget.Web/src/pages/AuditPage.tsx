import React, { useState } from 'react'
import {
  Card,
  Subtitle1,
  Caption1,
  Input,
  Button,
  Badge
} from '@fluentui/react-components'
import {
  Search24Regular,
  ArrowDownload24Regular,
  ShieldCheckmark24Regular
} from '@fluentui/react-icons'
import PageHeader from '@/components/shared/PageHeader'

export default function AuditPage() {
  const [searchTerm, setSearchTerm] = useState('')

  const auditEvents = [
    {
      id: 1045,
      timestamp: '2026-11-22T15:28:10Z',
      action: 'PUT /api/cycles/1/costlines/1/evidence',
      entityType: 'CostLine',
      entityId: '1',
      userId: 'user-cs-preparer-1',
      userName: 'Commercial Preparer 1',
      ipAddress: '10.240.12.44',
      details: 'Attached Microsoft 365 Enterprise renewal agreement document to cost line #1'
    },
    {
      id: 1044,
      timestamp: '2026-11-22T14:15:02Z',
      action: 'PUT /api/cycles/1/finance/lines/2/validate',
      entityType: 'FinanceValidation',
      entityId: '2',
      userId: 'user-fin-resource',
      userName: 'Senior Finance Validator',
      ipAddress: '10.240.18.91',
      details: 'Confirmed VAT-16 tax treatment and verified against SAP ECC vendor master #1000889'
    },
    {
      id: 1043,
      timestamp: '2026-11-22T11:40:22Z',
      action: 'POST /api/cycles/1/scenarios',
      entityType: 'ChallengeScenario',
      entityId: '1',
      userId: 'user-cs-head',
      userName: 'Head of Commercial Services',
      ipAddress: '10.240.10.15',
      details: 'Executed deterministic allocation engine with target ceiling KES 4,000,000,000'
    },
    {
      id: 1042,
      timestamp: '2026-11-21T16:50:00Z',
      action: 'PUT /api/cycles/1/departments/3/submission/submit',
      entityType: 'DepartmentSubmission',
      entityId: '3',
      userId: 'user-dfs-head',
      userName: 'Head of Digital Financial Services',
      ipAddress: '10.240.14.77',
      details: 'Attested and locked department OPEX proposals for Stage 2 review'
    }
  ]

  const filtered = auditEvents.filter(e =>
    e.action.toLowerCase().includes(searchTerm.toLowerCase()) ||
    e.userName.toLowerCase().includes(searchTerm.toLowerCase()) ||
    e.details.toLowerCase().includes(searchTerm.toLowerCase())
  )

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 20 }}>
      <PageHeader
        title="Bank SIEM Audit & Compliance Trail"
        subtitle="Immutable, tamper-protected record of all budget adjustments, overrides, approvals, and exports."
        actions={
          <Button appearance="primary" icon={<ArrowDownload24Regular />} style={{ backgroundColor: '#742774' }} onClick={() => alert('Audit log exported to CSV for NCBA SOC/SIEM.')}>
            Export to SIEM (CSV)
          </Button>
        }
      />

      {/* Security Banner */}
      <div style={{ display: 'flex', alignItems: 'center', gap: 12, backgroundColor: '#EBF3FC', padding: '12px 18px', borderRadius: 6, border: '1px solid #E5D1EC' }}>
        <ShieldCheckmark24Regular style={{ color: '#742774' }} />
        <span style={{ fontSize: 13, color: '#242424' }}>
          All events are cryptographically captured with Entra ID user principal names, timestamps, IP addresses, and payload diffs. Read-only for internal audit and risk officers.
        </span>
      </div>

      {/* Filter */}
      <div style={{ display: 'flex', justifyContent: 'space-between', backgroundColor: '#ffffff', padding: 14, borderRadius: 6, border: '1px solid #E0E4E8' }}>
        <Input
          contentBefore={<Search24Regular />}
          placeholder="Filter audit events by user, action, or details..."
          value={searchTerm}
          onChange={(e) => setSearchTerm(e.target.value)}
          style={{ width: 400 }}
        />
        <Badge appearance="tint" color="informative">Total: {filtered.length} Recorded Events</Badge>
      </div>

      {/* Audit Log Table */}
      <Card style={{ padding: 0 }}>
        <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: 13 }}>
          <thead>
            <tr style={{ backgroundColor: '#242424', color: '#ffffff', textAlign: 'left' }}>
              <th style={{ padding: '10px 12px' }}>Event ID</th>
              <th style={{ padding: '10px 12px' }}>UTC Timestamp</th>
              <th style={{ padding: '10px 12px' }}>Action & Path</th>
              <th style={{ padding: '10px 12px' }}>User Principal</th>
              <th style={{ padding: '10px 12px' }}>Client IP</th>
              <th style={{ padding: '10px 12px' }}>Audit Details</th>
            </tr>
          </thead>
          <tbody>
            {filtered.map((ev, i) => (
              <tr key={ev.id} style={{ borderBottom: '1px solid #EAEAEA', backgroundColor: i % 2 === 0 ? '#FFFFFF' : '#F9FBFC' }}>
                <td style={{ padding: '12px', fontWeight: 600, color: '#742774' }}>#{ev.id}</td>
                <td style={{ padding: '12px', fontFamily: 'monospace', fontSize: 12 }}>{new Date(ev.timestamp).toLocaleString()}</td>
                <td style={{ padding: '12px', fontFamily: 'monospace', fontSize: 12 }}>{ev.action}</td>
                <td style={{ padding: '12px' }}>
                  <div style={{ fontWeight: 600, color: '#242424' }}>{ev.userName}</div>
                  <Caption1 style={{ color: '#777' }}>{ev.userId}</Caption1>
                </td>
                <td style={{ padding: '12px', fontFamily: 'monospace' }}>{ev.ipAddress}</td>
                <td style={{ padding: '12px', color: '#444' }}>{ev.details}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </Card>
    </div>
  )
}
