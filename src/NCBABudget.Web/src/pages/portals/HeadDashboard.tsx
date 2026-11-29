import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import {
  Card,
  Subtitle1,
  Subtitle2,
  Caption1,
  Title3,
  Badge,
  ProgressBar,
  Button,
  Spinner,
} from '@fluentui/react-components'
import {
  BuildingBank24Regular,
  PeopleTeam24Regular,
  CheckmarkCircle24Regular,
  Clock24Regular,
  ArrowRight24Regular,
  Warning24Regular,
  Money24Regular,
} from '@fluentui/react-icons'
import PageHeader from '@/components/shared/PageHeader'
import { useAuthContext } from '@/context/AuthContext'
import { useCycleContext } from '@/context/CycleContext'
import apiClient from '@/services/apiClient'

interface DashboardData {
  cycleId: number
  totalKes: number
  totalLines: number
  validatedLines: number
  pendingValidationLines: number
  byDepartment: Array<{ departmentName: string; totalKes: number; lineCount: number }>
  byVendor: Array<{ vendorName: string; totalKes: number; serviceCount: number }>
}

interface EntryProgressData {
  totalLines: number
  confirmedLines: number
  unconfirmedLines: number
  openProposals: number
  totalVendors: number
  confirmedVendors: number
}

interface CycleSummary {
  id: number
  name: string
  year: number
  status: string
  stages: Array<{ stageNumber: number; name: string; status: string }>
}

export default function HeadDashboard() {
  const navigate = useNavigate()
  const { user } = useAuthContext()
  const { selectedCycleId } = useCycleContext()
  const cycleId = selectedCycleId || '1'

  const [cycle, setCycle] = useState<CycleSummary | null>(null)
  const [dashboard, setDashboard] = useState<DashboardData | null>(null)
  const [progress, setProgress] = useState<EntryProgressData | null>(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    let cancelled = false
    async function load() {
      setLoading(true)
      setError(null)
      try {
        const [cycleRes, dashRes] = await Promise.all([
          apiClient.get<CycleSummary>(`/cycles/${cycleId}`),
          apiClient.get<DashboardData>(`/cycles/${cycleId}/dashboard`),
        ])
        if (!cancelled) {
          setCycle(cycleRes.data)
          setDashboard(dashRes.data)
        }
        try {
          const progRes = await apiClient.get<EntryProgressData>(`/cycles/${cycleId}/entry/progress`)
          if (!cancelled) setProgress(progRes.data)
        } catch {
          // Entry progress endpoint may be unavailable before Phase 4 backend is running
        }
      } catch (err: unknown) {
        if (!cancelled) {
          const msg = err instanceof Error ? err.message : 'Unable to load cycle dashboard from API.'
          setError(msg)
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

  const formatKes = (val: number) => {
    if (val >= 1_000_000_000) return `KES ${(val / 1_000_000_000).toFixed(2)}B`
    if (val >= 1_000_000) return `KES ${(val / 1_000_000).toFixed(1)}M`
    return `KES ${val.toLocaleString()}`
  }

  const openStage = cycle?.stages?.find((s) => s.status === 'Open')
  const closedStages = cycle?.stages?.filter((s) => s.status === 'Closed').length ?? 0
  const totalStages = cycle?.stages?.length || 9
  const stageRatio = totalStages > 0 ? closedStages / totalStages : 0

  const financePct =
    dashboard && dashboard.totalLines > 0
      ? dashboard.validatedLines / dashboard.totalLines
      : 0

  const entryPct =
    progress && progress.totalLines > 0
      ? progress.confirmedLines / progress.totalLines
      : 0

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 24 }}>
      <PageHeader
        title={`Welcome, ${user?.name ?? 'Head of Commercial Services'}`}
        subtitle={`Central OPEX Budget Control • ${cycle ? `${cycle.name} (${cycle.status})` : `Cycle #${cycleId}`}`}
        actions={
          <div style={{ display: 'flex', gap: 12 }}>
            <Button appearance="outline" icon={<PeopleTeam24Regular />} onClick={() => navigate('/team')}>
              Commercial Services Team
            </Button>
            <Button
              appearance="primary"
              icon={<ArrowRight24Regular />}
              onClick={() => navigate(`/cycles/${cycleId}/entry`)}
            >
              Vendor Data Entry
            </Button>
          </div>
        }
      />

      {loading && (
        <div style={{ display: 'flex', alignItems: 'center', gap: 10, padding: 16 }}>
          <Spinner size="small" />
          <Caption1>Loading cycle metrics from backend…</Caption1>
        </div>
      )}

      {error && (
        <Card style={{ backgroundColor: '#FFF4CE', border: '1px solid #FDE7B0', padding: 14, borderRadius: 8 }}>
          <div style={{ display: 'flex', alignItems: 'center', gap: 10, color: '#8A5A00' }}>
            <Warning24Regular />
            <span style={{ fontSize: 13 }}>
              Live API data is currently unavailable ({error}). Start the API server to view real-time cycle figures.
            </span>
          </div>
        </Card>
      )}

      {/* Stage Progression Card */}
      <Card style={{ backgroundColor: '#FFFFFF', padding: 20, borderRadius: 12, border: '1px solid #EDEBE9' }}>
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 12 }}>
          <div>
            <Subtitle1 style={{ color: '#242424', fontWeight: 600 }}>Active Cycle & Workflow Stage</Subtitle1>
            <Caption1 style={{ color: '#616161', display: 'block' }}>
              {cycle?.name ?? `Budget Cycle #${cycleId}`} • {closedStages} of {totalStages} stages completed
            </Caption1>
          </div>
          <Badge appearance="tint" style={{ backgroundColor: '#F4EBF7', color: '#742774', fontSize: 13, padding: '6px 12px' }}>
            {openStage ? `Stage ${openStage.stageNumber}: ${openStage.name}` : 'Stage Status Pending'}
          </Badge>
        </div>
        <ProgressBar value={stageRatio} thickness="large" color="brand" />
      </Card>

      {/* KPI Cards */}
      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(220px, 1fr))', gap: 16 }}>
        <Card style={{ backgroundColor: '#FFFFFF', padding: 18, borderRadius: 10, border: '1px solid #EDEBE9' }}>
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
            <div>
              <Caption1 style={{ color: '#616161' }}>Total Budget (KES)</Caption1>
              <Title3 style={{ color: '#742774', margin: '4px 0', display: 'block' }}>
                {dashboard ? formatKes(dashboard.totalKes) : '—'}
              </Title3>
              <Caption1 style={{ color: '#616161' }}>
                {dashboard ? `${dashboard.totalLines} total cost lines` : 'Awaiting API'}
              </Caption1>
            </div>
            <Money24Regular style={{ color: '#742774', fontSize: 28 }} />
          </div>
        </Card>

        <Card style={{ backgroundColor: '#FFFFFF', padding: 18, borderRadius: 10, border: '1px solid #EDEBE9' }}>
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
            <div>
              <Caption1 style={{ color: '#616161' }}>Vendor/Service Confirmation</Caption1>
              <Title3 style={{ color: '#242424', margin: '4px 0', display: 'block' }}>
                {progress ? `${progress.confirmedLines} / ${progress.totalLines}` : '—'}
              </Title3>
              <ProgressBar value={entryPct} style={{ marginTop: 4 }} />
            </div>
            <BuildingBank24Regular style={{ color: '#742774', fontSize: 28 }} />
          </div>
        </Card>

        <Card style={{ backgroundColor: '#FFFFFF', padding: 18, borderRadius: 10, border: '1px solid #EDEBE9' }}>
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
            <div>
              <Caption1 style={{ color: '#616161' }}>Finance Validation</Caption1>
              <Title3 style={{ color: '#107C41', margin: '4px 0', display: 'block' }}>
                {dashboard ? `${dashboard.validatedLines} / ${dashboard.totalLines}` : '—'}
              </Title3>
              <ProgressBar value={financePct} color="success" style={{ marginTop: 4 }} />
            </div>
            <CheckmarkCircle24Regular style={{ color: '#107C41', fontSize: 28 }} />
          </div>
        </Card>

        <Card style={{ backgroundColor: '#FFFFFF', padding: 18, borderRadius: 10, border: '1px solid #EDEBE9' }}>
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
            <div>
              <Caption1 style={{ color: '#616161' }}>Open Dept Proposals</Caption1>
              <Title3 style={{ color: '#D83B01', margin: '4px 0', display: 'block' }}>
                {progress ? progress.openProposals : '—'}
              </Title3>
              <Caption1 style={{ color: '#616161' }}>Awaiting Commercial Services matching</Caption1>
            </div>
            <Clock24Regular style={{ color: '#D83B01', fontSize: 28 }} />
          </div>
        </Card>
      </div>

      {/* Outstanding Actions */}
      <Card style={{ backgroundColor: '#FFFFFF', padding: 20, borderRadius: 12, border: '1px solid #EDEBE9' }}>
        <Subtitle1 style={{ color: '#242424', fontWeight: 600, marginBottom: 12 }}>
          Outstanding Actions Requiring Attention
        </Subtitle1>
        <div style={{ display: 'flex', flexDirection: 'column', gap: 10 }}>
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', padding: '10px 14px', backgroundColor: '#FAF9F8', borderRadius: 8, border: '1px solid #EDEBE9' }}>
            <span style={{ fontSize: 13 }}>
              Review and confirm unconfirmed vendor/service cost lines ({progress?.unconfirmedLines ?? '—'} remaining)
            </span>
            <Button size="small" appearance="primary" onClick={() => navigate(`/cycles/${cycleId}/entry`)}>
              Open Entry Workspace
            </Button>
          </div>
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', padding: '10px 14px', backgroundColor: '#FAF9F8', borderRadius: 8, border: '1px solid #EDEBE9' }}>
            <span style={{ fontSize: 13 }}>
              Resolve open departmental proposals ({progress?.openProposals ?? '—'} open)
            </span>
            <Button size="small" appearance="outline" onClick={() => navigate(`/cycles/${cycleId}/entry?tab=proposals`)}>
              Review Proposals
            </Button>
          </div>
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', padding: '10px 14px', backgroundColor: '#FAF9F8', borderRadius: 8, border: '1px solid #EDEBE9' }}>
            <span style={{ fontSize: 13 }}>
              Manage Commercial Services Officer team assignments (max 3 authorised preparers)
            </span>
            <Button size="small" appearance="outline" onClick={() => navigate('/team')}>
              Manage Team
            </Button>
          </div>
        </div>
      </Card>

      {/* Spend by Department & Top Vendors */}
      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(360px, 1fr))', gap: 20 }}>
        <Card style={{ backgroundColor: '#FFFFFF', padding: 20, borderRadius: 12, border: '1px solid #EDEBE9' }}>
          <Subtitle2 style={{ color: '#242424', marginBottom: 12 }}>Spend by Department</Subtitle2>
          {dashboard?.byDepartment?.length ? (
            <div style={{ display: 'flex', flexDirection: 'column', gap: 8 }}>
              {dashboard.byDepartment.slice(0, 8).map((d) => (
                <div key={d.departmentName} style={{ display: 'flex', justifyContent: 'space-between', fontSize: 13, padding: '6px 0', borderBottom: '1px solid #F3F2F1' }}>
                  <span>{d.departmentName} ({d.lineCount} lines)</span>
                  <strong>{formatKes(d.totalKes)}</strong>
                </div>
              ))}
            </div>
          ) : (
            <Caption1 style={{ color: '#616161' }}>No department spend data available.</Caption1>
          )}
        </Card>

        <Card style={{ backgroundColor: '#FFFFFF', padding: 20, borderRadius: 12, border: '1px solid #EDEBE9' }}>
          <Subtitle2 style={{ color: '#242424', marginBottom: 12 }}>Top Vendors by Spend</Subtitle2>
          {dashboard?.byVendor?.length ? (
            <div style={{ display: 'flex', flexDirection: 'column', gap: 8 }}>
              {dashboard.byVendor.slice(0, 8).map((v) => (
                <div key={v.vendorName} style={{ display: 'flex', justifyContent: 'space-between', fontSize: 13, padding: '6px 0', borderBottom: '1px solid #F3F2F1' }}>
                  <span>{v.vendorName} ({v.serviceCount} services)</span>
                  <strong>{formatKes(v.totalKes)}</strong>
                </div>
              ))}
            </div>
          ) : (
            <Caption1 style={{ color: '#616161' }}>No vendor spend data available.</Caption1>
          )}
        </Card>
      </div>
    </div>
  )
}
