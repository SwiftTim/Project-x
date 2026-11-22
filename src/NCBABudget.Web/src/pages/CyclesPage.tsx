import React from 'react'
import { useNavigate } from 'react-router-dom'
import {
  Card,
  Subtitle1,
  Caption1,
  Badge,
  Button
} from '@fluentui/react-components'
import { Add24Regular, ArrowRight24Regular, Calendar24Regular } from '@fluentui/react-icons'
import PageHeader from '@/components/shared/PageHeader'
import { useCycles } from '@/hooks/useCycles'

export default function CyclesPage() {
  const navigate = useNavigate()
  const { data: cycles, isLoading } = useCycles()

  const list = cycles && cycles.length > 0 ? cycles : [
    {
      id: 1,
      name: 'FY2027 OPEX Budget Cycle',
      year: 2027,
      status: 'Open',
      startDate: '2026-10-01',
      endDate: '2026-12-15',
      baselineYear: 2026,
      defaultCpiPct: 3.0,
      currentStageName: 'Stage 2: Commercial & Finance Validation'
    },
    {
      id: 2,
      name: 'FY2026 OPEX Budget (Approved Baseline)',
      year: 2026,
      status: 'Closed',
      startDate: '2025-10-01',
      endDate: '2025-12-10',
      baselineYear: 2025,
      defaultCpiPct: 3.0,
      currentStageName: 'Stage 8: Archived'
    }
  ]

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 20 }}>
      <PageHeader
        title="Annual Budget Cycles"
        subtitle="Manage active planning cycles, baseline roll-forwards, and approval stages."
        actions={
          <Button
            appearance="primary"
            icon={<Add24Regular />}
            style={{ backgroundColor: '#004C97' }}
            onClick={() => navigate('/admin')}
          >
            Create New Cycle
          </Button>
        }
      />

      <div style={{ display: 'flex', flexDirection: 'column', gap: 14 }}>
        {list.map((cycle) => (
          <Card key={cycle.id} style={{ padding: 20, cursor: 'pointer' }} onClick={() => navigate(`/cycles/${cycle.id}`)}>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
              <div>
                <div style={{ display: 'flex', alignItems: 'center', gap: 12 }}>
                  <Subtitle1 style={{ color: '#002B54', fontWeight: 600 }}>{cycle.name}</Subtitle1>
                  <Badge appearance="filled" color={cycle.status === 'Open' ? 'brand' : 'informative'} style={{ backgroundColor: cycle.status === 'Open' ? '#004C97' : '#666' }}>
                    {cycle.status}
                  </Badge>
                </div>
                <div style={{ display: 'flex', gap: 24, marginTop: 8, color: '#666', fontSize: 13 }}>
                  <span>Baseline Year: <strong>{cycle.baselineYear}</strong></span>
                  <span>Planning CPI: <strong>{cycle.defaultCpiPct}%</strong></span>
                  <span>Window: <strong>{new Date(cycle.startDate).toLocaleDateString()} - {new Date(cycle.endDate).toLocaleDateString()}</strong></span>
                </div>
              </div>
              <Button icon={<ArrowRight24Regular />} appearance="subtle">Open Cycle</Button>
            </div>
          </Card>
        ))}
      </div>
    </div>
  )
}
