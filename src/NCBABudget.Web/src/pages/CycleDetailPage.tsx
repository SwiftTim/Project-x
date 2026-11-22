import React from 'react'
import { useParams, useNavigate } from 'react-router-dom'
import {
  Card,
  Subtitle1,
  Subtitle2,
  Caption1,
  Badge,
  Button
} from '@fluentui/react-components'
import {
  CheckmarkCircle24Regular,
  Clock24Regular,
  Play24Regular,
  ArrowRight24Regular
} from '@fluentui/react-icons'
import PageHeader from '@/components/shared/PageHeader'
import { useCycle } from '@/hooks/useCycles'

export default function CycleDetailPage() {
  const { cycleId } = useParams()
  const navigate = useNavigate()
  const { data: cycle } = useCycle(Number(cycleId) || 1)

  const stages = [
    { num: 0, title: 'Cycle Configuration', owner: 'Cycle Admin & Head of CS', window: 'Config window', status: 'Closed', desc: 'Baseline frozen, initial CPI & FX policy configured, preparers appointed.' },
    { num: 1, title: 'Department Review & Proposals', owner: 'Department Heads & Delegates', window: '2 weeks (~Nov 1 - Nov 15)', status: 'Closed', desc: '15 departments reviewed rolled-forward services and submitted new proposals with ROI.' },
    { num: 2, title: 'Commercial & Finance Validation', owner: 'Commercial Preparers & Finance Resource', window: '2 weeks (~Nov 16 - Nov 30)', status: 'Open', desc: 'Reconcile LPOs, apply pricing/CPI, verify tax treatments, and issue Finance Certificate.', active: true },
    { num: 3, title: 'Business Performance Review', owner: 'Head of Business Performance', window: '3 days', status: 'Pending', desc: 'Review drivers, trends, cost-saving levers and cross-department synergies.' },
    { num: 4, title: 'Group Director Challenge', owner: 'Group Director Tech & Ops', window: 'Executive Stage', status: 'Pending', desc: 'Review 8-slide management pack, set spending ceiling target (e.g. KES 4.0B).' },
    { num: 5, title: 'Finance Challenge', owner: 'Finance Director', window: 'Executive Stage', status: 'Pending', desc: 'Review affordability, funding limits, and validate existing cost levers.' },
    { num: 6, title: 'Scenario Design & Dept Response', owner: 'Head of CS & Department Heads', window: '3 days turnaround', status: 'Pending', desc: 'Deterministic allocation engine allocates cuts based on flexible spend and additions. Departments respond or appeal.' },
    { num: 7, title: 'Final Reconciliation & Approval', owner: 'Group Director & Finance Director', window: '1 week', status: 'Pending', desc: 'Appeals resolved, final snapshot locked with Board of Directors approval.' },
    { num: 8, title: 'Publish & Archive', owner: 'Cycle Administrator', window: 'Archive', status: 'Pending', desc: 'Generate master Excel and seed 2028 baseline.' }
  ]

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 24 }}>
      <PageHeader
        title={`FY2027 OPEX Budget Cycle Workflow`}
        subtitle="End-to-end 9-stage governance timeline • Controlled stage gates"
        actions={
          <Button appearance="primary" style={{ backgroundColor: '#004C97' }} onClick={() => navigate(`/cycles/${cycleId}/finance`)}>
            Go to Finance Workbench
          </Button>
        }
      />

      <div style={{ display: 'flex', flexDirection: 'column', gap: 14 }}>
        {stages.map((s) => (
          <Card
            key={s.num}
            style={{
              padding: 18,
              borderLeft: s.status === 'Open' ? '6px solid #004C97' : s.status === 'Closed' ? '6px solid #00A389' : '6px solid #C4D1DE',
              backgroundColor: s.status === 'Open' ? '#FFFFFF' : '#FAFCFF'
            }}
          >
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
              <div style={{ display: 'flex', alignItems: 'flex-start', gap: 16 }}>
                <div style={{
                  width: 36,
                  height: 36,
                  borderRadius: '50%',
                  backgroundColor: s.status === 'Closed' ? '#E6F8F4' : s.status === 'Open' ? '#E5F0FA' : '#F0F2F5',
                  color: s.status === 'Closed' ? '#00A389' : s.status === 'Open' ? '#004C97' : '#999',
                  display: 'flex',
                  alignItems: 'center',
                  justifyContent: 'center',
                  fontWeight: 'bold',
                  fontSize: 16
                }}>
                  {s.status === 'Closed' ? <CheckmarkCircle24Regular /> : s.num}
                </div>
                <div>
                  <div style={{ display: 'flex', alignItems: 'center', gap: 12 }}>
                    <Subtitle2 style={{ color: '#002B54' }}>Stage {s.num}: {s.title}</Subtitle2>
                    <Badge appearance="filled" color={s.status === 'Open' ? 'brand' : s.status === 'Closed' ? 'success' : 'informative'} style={{ backgroundColor: s.status === 'Open' ? '#004C97' : undefined }}>
                      {s.status}
                    </Badge>
                  </div>
                  <Caption1 style={{ color: '#666', display: 'block', marginTop: 4 }}>
                    Owner: <strong>{s.owner}</strong> • Window: {s.window}
                  </Caption1>
                  <p style={{ margin: '6px 0 0 0', fontSize: 13, color: '#444' }}>
                    {s.desc}
                  </p>
                </div>
              </div>

              {s.status === 'Open' && (
                <Button appearance="primary" icon={<ArrowRight24Regular />} style={{ backgroundColor: '#004C97' }} onClick={() => navigate(`/cycles/${cycleId}/costlines`)}>
                  Manage Lines
                </Button>
              )}
            </div>
          </Card>
        ))}
      </div>
    </div>
  )
}
