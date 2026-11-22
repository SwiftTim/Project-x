import React, { useState } from 'react'
import {
  Card,
  Subtitle1,
  Subtitle2,
  Caption1,
  Title3,
  Badge,
  Button,
  Input,
  Dialog,
  DialogTrigger,
  DialogSurface,
  DialogTitle,
  DialogBody,
  DialogActions,
  DialogContent,
  Field,
  Textarea
} from '@fluentui/react-components'
import {
  TargetArrow24Regular,
  Play24Regular,
  ShieldCheckmark24Regular,
  ArrowReset24Regular
} from '@fluentui/react-icons'
import PageHeader from '@/components/shared/PageHeader'
import { useScenarios } from '@/hooks/useCycles'

export default function ScenariosPage() {
  const [targetCeilingKes, setTargetCeilingKes] = useState<number>(4000000000) // 4.0 Billion
  const [weightFlexible, setWeightFlexible] = useState<number>(50)
  const [weightAdditions, setWeightAdditions] = useState<number>(50)
  const [isAppealModalOpen, setIsAppealModalOpen] = useState(false)
  const [appealReason, setAppealReason] = useState('')

  const currentTotal = 6850000000 // 6.85 Billion KES
  const gap = currentTotal - targetCeilingKes

  // Demo department fair-allocation test case based on worked example in Section 10.5
  const deptAllocations = [
    {
      deptName: 'IT Operations & Infrastructure',
      flexibleSpend: 1800000000,
      proposedAdditions: 450000000,
      combinedShare: 38.5,
      allocatedCut: 1097250000,
      revisedBudget: 1352750000,
      status: 'Target Issued',
      canAppeal: true
    },
    {
      deptName: 'Core Banking & Enterprise Apps',
      flexibleSpend: 1400000000,
      proposedAdditions: 320000000,
      combinedShare: 29.8,
      allocatedCut: 849300000,
      revisedBudget: 1130700000,
      status: 'Target Issued',
      canAppeal: true
    },
    {
      deptName: 'Digital Financial Services',
      flexibleSpend: 900000000,
      proposedAdditions: 280000000,
      combinedShare: 21.4,
      allocatedCut: 609900000,
      revisedBudget: 510100000,
      status: 'Appealed',
      canAppeal: false
    },
    {
      deptName: 'Cybersecurity & Governance',
      flexibleSpend: 350000000,
      proposedAdditions: 60000000,
      combinedShare: 6.8,
      allocatedCut: 193800000,
      revisedBudget: 586200000,
      status: 'Protected Limited',
      canAppeal: true
    },
    {
      deptName: 'Data & Analytics (DMO)',
      flexibleSpend: 250000000,
      proposedAdditions: 40000000,
      combinedShare: 3.5,
      allocatedCut: 99750000,
      revisedBudget: 420250000,
      status: 'Target Issued',
      canAppeal: true
    }
  ]

  const formatKes = (val: number) => {
    if (val >= 1000000000) return `KES ${(val / 1000000000).toFixed(2)}B`
    if (val >= 1000000) return `KES ${(val / 1000000).toFixed(1)}M`
    return `KES ${val.toLocaleString()}`
  }

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 24 }}>
      <PageHeader
        title="Budget Challenge & Scenario Engine"
        subtitle="Stage 4-6 Governance • Deterministic, explainable reduction engine. Allocates targets fairly based on flexible spend and proposed additions."
        actions={
          <div style={{ display: 'flex', gap: 12 }}>
            <Button appearance="outline" icon={<ArrowReset24Regular />}>Reset to Baseline</Button>
            <Button appearance="primary" icon={<Play24Regular />} style={{ backgroundColor: '#004C97' }} onClick={() => alert('Allocation engine re-computed. Department shares updated.')}>
              Run Allocation Engine
            </Button>
          </div>
        }
      />

      {/* Target Ceiling & Gap Banner */}
      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(3, 1fr)', gap: 16 }}>
        <Card style={{ borderLeft: '4px solid #004C97' }}>
          <Caption1 style={{ color: '#666' }}>CURRENT SUBMITTED PORTFOLIO</Caption1>
          <Title3 style={{ color: '#002B54', marginTop: 4 }}>{formatKes(currentTotal)}</Title3>
          <Caption1 style={{ color: '#777', marginTop: 4 }}>15 Departments • 214 Lines</Caption1>
        </Card>
        <Card style={{ borderLeft: '4px solid #E8B84B' }}>
          <Caption1 style={{ color: '#666' }}>EXECUTIVE CEILING TARGET</Caption1>
          <Title3 style={{ color: '#004C97', marginTop: 4 }}>{formatKes(targetCeilingKes)}</Title3>
          <Caption1 style={{ color: '#777', marginTop: 4 }}>Set by Group Director (Stage 4)</Caption1>
        </Card>
        <Card style={{ borderLeft: '4px solid #E06D53' }}>
          <Caption1 style={{ color: '#666' }}>PORTFOLIO REDUCTION GAP</Caption1>
          <Title3 style={{ color: '#E06D53', marginTop: 4 }}>-{formatKes(gap)}</Title3>
          <Caption1 style={{ color: '#777', marginTop: 4 }}>41.6% Reduction Required</Caption1>
        </Card>
      </div>

      {/* Engine Controls Card */}
      <Card style={{ padding: 20 }}>
        <Subtitle1 style={{ color: '#002B54', marginBottom: 12 }}>Deterministic Allocation Metrics (Head of Commercial Services)</Subtitle1>
        <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr 1fr', gap: 24 }}>
          <div>
            <label style={{ fontSize: 13, fontWeight: 600, display: 'block', marginBottom: 6 }}>
              Target Ceiling (KES):
            </label>
            <Input
              type="number"
              value={targetCeilingKes.toString()}
              onChange={(e) => setTargetCeilingKes(Number(e.target.value))}
              style={{ width: '100%' }}
            />
          </div>
          <div>
            <label style={{ fontSize: 13, fontWeight: 600, display: 'block', marginBottom: 6 }}>
              Weight: Flexible Spend Share ({weightFlexible}%):
            </label>
            <input
              type="range"
              min="0"
              max="100"
              value={weightFlexible}
              onChange={(e) => {
                setWeightFlexible(Number(e.target.value))
                setWeightAdditions(100 - Number(e.target.value))
              }}
              style={{ width: '100%', accentColor: '#004C97' }}
            />
          </div>
          <div>
            <label style={{ fontSize: 13, fontWeight: 600, display: 'block', marginBottom: 6 }}>
              Weight: Proposed Additions ({weightAdditions}%):
            </label>
            <input
              type="range"
              min="0"
              max="100"
              value={weightAdditions}
              onChange={(e) => {
                setWeightAdditions(Number(e.target.value))
                setWeightFlexible(100 - Number(e.target.value))
              }}
              style={{ width: '100%', accentColor: '#E8B84B' }}
            />
          </div>
        </div>

        <div style={{ display: 'flex', alignItems: 'center', gap: 8, marginTop: 16, padding: '10px 14px', backgroundColor: '#F0F4F8', borderRadius: 6 }}>
          <ShieldCheckmark24Regular style={{ color: '#00A389' }} />
          <Caption1 style={{ color: '#333' }}>
            <strong>Protected Spend Locked:</strong> Contractual minimums, regulatory/security controls, and Finance-confirmed unpaid obligations are exempt from percentage cuts.
          </Caption1>
        </div>
      </Card>

      {/* Allocation Results Table */}
      <Card style={{ padding: 20 }}>
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 16 }}>
          <div>
            <Subtitle1 style={{ color: '#002B54' }}>Department Target Allocation (3-Day Turnaround)</Subtitle1>
            <Caption1 style={{ color: '#666' }}>
              Departments with larger discretionary additions bear a proportionally higher share of cuts.
            </Caption1>
          </div>
          <Button appearance="primary" style={{ backgroundColor: '#004C97' }} onClick={() => alert('Targets published to all 15 Department Heads. 3-day countdown initiated.')}>
            Publish Department Targets
          </Button>
        </div>

        <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: 13 }}>
          <thead>
            <tr style={{ backgroundColor: '#F0F4F8', textAlign: 'left', color: '#002B54' }}>
              <th style={{ padding: '10px 8px' }}>Department</th>
              <th style={{ padding: '10px 8px', textAlign: 'right' }}>Flexible Spend</th>
              <th style={{ padding: '10px 8px', textAlign: 'right' }}>Proposed Additions</th>
              <th style={{ padding: '10px 8px', textAlign: 'center' }}>Allocation Share</th>
              <th style={{ padding: '10px 8px', textAlign: 'right' }}>Allocated Cut (KES)</th>
              <th style={{ padding: '10px 8px', textAlign: 'right' }}>Revised Ceiling</th>
              <th style={{ padding: '10px 8px', textAlign: 'center' }}>Response Status</th>
              <th style={{ padding: '10px 8px', textAlign: 'center' }}>Action</th>
            </tr>
          </thead>
          <tbody>
            {deptAllocations.map((d, i) => (
              <tr key={i} style={{ borderBottom: '1px solid #E0E4E8' }}>
                <td style={{ padding: '12px 8px', fontWeight: 600, color: '#002B54' }}>{d.deptName}</td>
                <td style={{ padding: '12px 8px', textAlign: 'right', fontFamily: 'monospace' }}>{formatKes(d.flexibleSpend)}</td>
                <td style={{ padding: '12px 8px', textAlign: 'right', fontFamily: 'monospace', color: '#004C97' }}>{formatKes(d.proposedAdditions)}</td>
                <td style={{ padding: '12px 8px', textAlign: 'center' }}>
                  <Badge appearance="tint" color="informative">{d.combinedShare}%</Badge>
                </td>
                <td style={{ padding: '12px 8px', textAlign: 'right', fontWeight: 600, color: '#E06D53' }}>
                  -{formatKes(d.allocatedCut)}
                </td>
                <td style={{ padding: '12px 8px', textAlign: 'right', fontWeight: 700, color: '#002B54' }}>
                  {formatKes(d.revisedBudget)}
                </td>
                <td style={{ padding: '12px 8px', textAlign: 'center' }}>
                  <Badge appearance="filled" color={d.status === 'Appealed' ? 'danger' : d.status === 'Protected Limited' ? 'warning' : 'brand'}>
                    {d.status}
                  </Badge>
                </td>
                <td style={{ padding: '12px 8px', textAlign: 'center' }}>
                  <Button
                    size="small"
                    appearance="outline"
                    disabled={!d.canAppeal}
                    onClick={() => setIsAppealModalOpen(true)}
                  >
                    Raise Appeal
                  </Button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </Card>

      {/* Appeal Dialog */}
      <Dialog open={isAppealModalOpen} onOpenChange={(_, d) => setIsAppealModalOpen(d.open)}>
        <DialogSurface>
          <DialogBody>
            <DialogTitle>Raise Department Budget Appeal</DialogTitle>
            <DialogContent style={{ display: 'flex', flexDirection: 'column', gap: 14, marginTop: 12 }}>
              <Caption1 style={{ color: '#666' }}>
                Appeals must cite risk to core banking system integrity, statutory safety/compliance requirements, or negative ROI.
              </Caption1>
              <Field label="Justification & Risk of Cut" required>
                <Textarea
                  value={appealReason}
                  onChange={(e) => setAppealReason(e.target.value)}
                  placeholder="e.g. Cutting the digital channel USSD gateway maintenance will directly impact mobile banking availability and breach Central Bank of Kenya operational resilience directives..."
                  rows={4}
                />
              </Field>
            </DialogContent>
            <DialogActions>
              <Button appearance="secondary" onClick={() => setIsAppealModalOpen(false)}>Cancel</Button>
              <Button appearance="primary" style={{ backgroundColor: '#004C97' }} onClick={() => { alert('Appeal formally submitted to Head of Commercial Services.'); setIsAppealModalOpen(false); }}>
                Submit Appeal
              </Button>
            </DialogActions>
          </DialogBody>
        </DialogSurface>
      </Dialog>
    </div>
  )
}
