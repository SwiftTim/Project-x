import React, { useState } from 'react'
import { useParams, useNavigate } from 'react-router-dom'
import {
  Card,
  Subtitle1,
  Subtitle2,
  Caption1,
  Badge,
  Button,
  Dialog,
  DialogTrigger,
  DialogSurface,
  DialogTitle,
  DialogBody,
  DialogActions,
  DialogContent,
  Field,
  Input
} from '@fluentui/react-components'
import {
  CheckmarkCircle24Regular,
  PeopleTeam24Regular,
  Lightbulb24Regular,
  Send24Regular
} from '@fluentui/react-icons'
import PageHeader from '@/components/shared/PageHeader'
import { useDepartmentSubmission } from '@/hooks/useDepartment'

export default function DepartmentPage() {
  const { deptId } = useParams()
  const navigate = useNavigate()
  const [isDelegateModalOpen, setIsDelegateModalOpen] = useState(false)
  const [delegateEmail, setDelegateEmail] = useState('')
  const [delegateName, setDelegateName] = useState('')

  const { data: submission } = useDepartmentSubmission(1, Number(deptId) || 1)

  // Demo fallback
  const sub = submission ?? {
    departmentName: 'Digital Financial Services',
    status: 'Draft',
    submittedBy: '',
    proposals: [
      {
        id: 1,
        serviceName: 'Enhanced Real-Time Fraud & Anti-Money Laundering Detection',
        suggestedVendor: 'NICE Actimize Systems',
        costEstimate: 45000000,
        currency: 'KES',
        priority: 'Must',
        roiEstimate: 'Reduces fraud losses by KES 120M annually',
        status: 'Draft'
      },
      {
        id: 2,
        serviceName: 'Open Banking API Developer Portal Expansion',
        suggestedVendor: 'Google Cloud Apigee',
        costEstimate: 28000000,
        currency: 'KES',
        priority: 'Should',
        roiEstimate: 'Enables 14 fintech integrations, generating KES 65M fees',
        status: 'Draft'
      }
    ]
  }

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 24 }}>
      <PageHeader
        title={`${sub.departmentName} — OPEX Budget Workspace`}
        subtitle="Department Head Review • Authorize up to 2 preparation delegates, review existing services, and submit proposals."
        actions={
          <div style={{ display: 'flex', gap: 12 }}>
            <Button
              appearance="outline"
              icon={<PeopleTeam24Regular />}
              onClick={() => setIsDelegateModalOpen(true)}
            >
              Manage Delegates (Max 2)
            </Button>
            <Button
              appearance="primary"
              icon={<Send24Regular />}
              style={{ backgroundColor: '#004C97' }}
              onClick={() => alert('Department submission attested and locked for Stage 2 Commercial review.')}
            >
              Attest & Submit Department
            </Button>
          </div>
        }
      />

      {/* Submission Status Card */}
      <Card style={{ padding: 18, borderLeft: '5px solid #004C97' }}>
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
          <div>
            <Subtitle2 style={{ color: '#002B54' }}>Department Submission Status</Subtitle2>
            <Caption1 style={{ color: '#666' }}>
              Once attested by the Department Head, edit access locks and proposals transfer to Commercial Services.
            </Caption1>
          </div>
          <Badge appearance="filled" color="brand" style={{ backgroundColor: '#004C97' }}>
            {sub.status}
          </Badge>
        </div>
      </Card>

      {/* Proposals Section */}
      <Card style={{ padding: 20 }}>
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 16 }}>
          <Subtitle1 style={{ color: '#002B54' }}>Proposed New / Changed Services ({sub.proposals?.length ?? 0})</Subtitle1>
          <Button appearance="primary" icon={<Lightbulb24Regular />} style={{ backgroundColor: '#004C97' }} onClick={() => navigate('/cycles/1/proposals')}>
            Create New Proposal
          </Button>
        </div>

        <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: 13 }}>
          <thead>
            <tr style={{ backgroundColor: '#F0F4F8', textAlign: 'left', color: '#002B54' }}>
              <th style={{ padding: '10px 8px' }}>Service Name</th>
              <th style={{ padding: '10px 8px' }}>Vendor Suggestion</th>
              <th style={{ padding: '10px 8px', textAlign: 'right' }}>Cost Estimate</th>
              <th style={{ padding: '10px 8px' }}>Priority</th>
              <th style={{ padding: '10px 8px' }}>Expected ROI / Benefit</th>
              <th style={{ padding: '10px 8px', textAlign: 'center' }}>Status</th>
            </tr>
          </thead>
          <tbody>
            {sub.proposals?.map((p: any) => (
              <tr key={p.id} style={{ borderBottom: '1px solid #E0E4E8' }}>
                <td style={{ padding: '12px 8px', fontWeight: 600, color: '#002B54' }}>{p.serviceName}</td>
                <td style={{ padding: '12px 8px' }}>{p.suggestedVendor}</td>
                <td style={{ padding: '12px 8px', textAlign: 'right', fontWeight: 600 }}>{p.currency} {p.costEstimate.toLocaleString()}</td>
                <td style={{ padding: '12px 8px' }}>
                  <Badge appearance="tint" color={p.priority === 'Must' ? 'danger' : 'informative'}>{p.priority}</Badge>
                </td>
                <td style={{ padding: '12px 8px', color: '#555' }}>{p.roiEstimate}</td>
                <td style={{ padding: '12px 8px', textAlign: 'center' }}>
                  <Badge appearance="filled" color="brand">{p.status}</Badge>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </Card>

      {/* Delegate Modal */}
      <Dialog open={isDelegateModalOpen} onOpenChange={(_, d) => setIsDelegateModalOpen(d.open)}>
        <DialogSurface>
          <DialogBody>
            <DialogTitle>Appoint Department Delegate</DialogTitle>
            <DialogContent style={{ display: 'flex', flexDirection: 'column', gap: 14, marginTop: 12 }}>
              <Caption1 style={{ color: '#666' }}>
                In accordance with NCBA policy, up to 2 staff members may be appointed as preparation delegates. Delegates can draft proposals but cannot attest final submissions.
              </Caption1>
              <Field label="Delegate Full Name" required>
                <Input value={delegateName} onChange={(e) => setDelegateName(e.target.value)} placeholder="e.g. John Kamau" />
              </Field>
              <Field label="NCBA Corporate Email (Entra ID)" required>
                <Input value={delegateEmail} onChange={(e) => setDelegateEmail(e.target.value)} placeholder="jkamau@ncbagroup.com" />
              </Field>
            </DialogContent>
            <DialogActions>
              <Button appearance="secondary" onClick={() => setIsDelegateModalOpen(false)}>Cancel</Button>
              <Button appearance="primary" style={{ backgroundColor: '#004C97' }} onClick={() => { alert('Delegate appointed via Entra ID directory.'); setIsDelegateModalOpen(false); }}>
                Save Delegate
              </Button>
            </DialogActions>
          </DialogBody>
        </DialogSurface>
      </Dialog>
    </div>
  )
}
