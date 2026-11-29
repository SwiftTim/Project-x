import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import {
  Card,
  Subtitle1,
  Caption1,
  Title3,
  ProgressBar,
  Button,
  Spinner,
} from '@fluentui/react-components'
import {
  BuildingBank24Regular,
  CheckmarkCircle24Regular,
  Clock24Regular,
  Lightbulb24Regular,
  ArrowRight24Regular,
  Warning24Regular,
} from '@fluentui/react-icons'
import PageHeader from '@/components/shared/PageHeader'
import { useAuthContext } from '@/context/AuthContext'
import { useCycleContext } from '@/context/CycleContext'
import apiClient from '@/services/apiClient'

interface EntryProgressData {
  cycleId: number
  cycleName?: string
  totalLines: number
  confirmedLines: number
  unconfirmedLines: number
  openProposals: number
  totalVendors: number
  confirmedVendors: number
}

export default function PreparerWorkspace() {
  const navigate = useNavigate()
  const { user } = useAuthContext()
  const { selectedCycleId } = useCycleContext()
  const cycleId = selectedCycleId || '1'

  const [progress, setProgress] = useState<EntryProgressData | null>(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    let cancelled = false
    async function load() {
      setLoading(true)
      setError(null)
      try {
        const res = await apiClient.get<EntryProgressData>(`/cycles/${cycleId}/entry/progress`)
        if (!cancelled) setProgress(res.data)
      } catch (err: unknown) {
        if (!cancelled) {
          setError(err instanceof Error ? err.message : 'Unable to load preparer progress.')
        }
      } finally {
        if (!cancelled) setLoading(false)
      }
    }
    void load()
    return () => {
      cancelled = true
    }
  }, [cycleId])

  const completionRatio =
    progress && progress.totalLines > 0
      ? progress.confirmedLines / progress.totalLines
      : 0

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 24 }}>
      <PageHeader
        title={`Commercial Services Workspace — ${user?.name ?? 'Officer'}`}
        subtitle={`Vendor Cost Data Entry & Departmental Proposal Matching • ${progress?.cycleName ?? `Cycle #${cycleId}`}`}
        actions={
          <div style={{ display: 'flex', gap: 12 }}>
            <Button
              appearance="outline"
              icon={<Lightbulb24Regular />}
              onClick={() => navigate(`/cycles/${cycleId}/entry?tab=proposals`)}
            >
              Review Department Proposals
            </Button>
            <Button
              appearance="primary"
              icon={<ArrowRight24Regular />}
              onClick={() => navigate(`/cycles/${cycleId}/entry`)}
            >
              Continue Vendor Data Entry
            </Button>
          </div>
        }
      />

      {loading && (
        <div style={{ display: 'flex', alignItems: 'center', gap: 10 }}>
          <Spinner size="small" />
          <Caption1>Loading workspace progress…</Caption1>
        </div>
      )}

      {error && (
        <Card style={{ backgroundColor: '#FFF4CE', border: '1px solid #FDE7B0', padding: 14, borderRadius: 8 }}>
          <div style={{ display: 'flex', alignItems: 'center', gap: 10, color: '#8A5A00' }}>
            <Warning24Regular />
            <span style={{ fontSize: 13 }}>
              Entry progress unavailable ({error}). You can still open the Vendor Data Entry screen when the API is online.
            </span>
          </div>
        </Card>
      )}

      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(220px, 1fr))', gap: 16 }}>
        <Card style={{ backgroundColor: '#FFFFFF', padding: 18, borderRadius: 10, border: '1px solid #EDEBE9' }}>
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
            <div>
              <Caption1 style={{ color: '#616161' }}>Services / Cost Lines</Caption1>
              <Title3 style={{ color: '#742774', margin: '4px 0', display: 'block' }}>
                {progress ? progress.totalLines : '—'}
              </Title3>
              <Caption1 style={{ color: '#616161' }}>
                Across {progress?.totalVendors ?? '—'} vendors
              </Caption1>
            </div>
            <BuildingBank24Regular style={{ color: '#742774', fontSize: 28 }} />
          </div>
        </Card>

        <Card style={{ backgroundColor: '#FFFFFF', padding: 18, borderRadius: 10, border: '1px solid #EDEBE9' }}>
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
            <div>
              <Caption1 style={{ color: '#616161' }}>Confirmed Lines</Caption1>
              <Title3 style={{ color: '#107C41', margin: '4px 0', display: 'block' }}>
                {progress ? progress.confirmedLines : '—'}
              </Title3>
              <Caption1 style={{ color: '#107C41' }}>Saved & verified</Caption1>
            </div>
            <CheckmarkCircle24Regular style={{ color: '#107C41', fontSize: 28 }} />
          </div>
        </Card>

        <Card style={{ backgroundColor: '#FFFFFF', padding: 18, borderRadius: 10, border: '1px solid #EDEBE9' }}>
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
            <div>
              <Caption1 style={{ color: '#616161' }}>Outstanding Lines</Caption1>
              <Title3 style={{ color: '#D83B01', margin: '4px 0', display: 'block' }}>
                {progress ? progress.unconfirmedLines : '—'}
              </Title3>
              <Caption1 style={{ color: '#616161' }}>Require review & confirmation</Caption1>
            </div>
            <Clock24Regular style={{ color: '#D83B01', fontSize: 28 }} />
          </div>
        </Card>

        <Card style={{ backgroundColor: '#FFFFFF', padding: 18, borderRadius: 10, border: '1px solid #EDEBE9' }}>
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
            <div>
              <Caption1 style={{ color: '#616161' }}>Open Dept Proposals</Caption1>
              <Title3 style={{ color: '#742774', margin: '4px 0', display: 'block' }}>
                {progress ? progress.openProposals : '—'}
              </Title3>
              <Caption1 style={{ color: '#616161' }}>Pending matching decision</Caption1>
            </div>
            <Lightbulb24Regular style={{ color: '#742774', fontSize: 28 }} />
          </div>
        </Card>
      </div>

      <Card style={{ backgroundColor: '#FFFFFF', padding: 20, borderRadius: 12, border: '1px solid #EDEBE9' }}>
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 10 }}>
          <Subtitle1 style={{ color: '#242424', fontWeight: 600 }}>Entry Completion Progress</Subtitle1>
          <Caption1 style={{ fontWeight: 600, color: '#742774' }}>
            {Math.round(completionRatio * 100)}% Complete
          </Caption1>
        </div>
        <ProgressBar value={completionRatio} thickness="large" color="brand" />
      </Card>
    </div>
  )
}
