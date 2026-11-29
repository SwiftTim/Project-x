import React, { useState } from 'react'
import {
  Card,
  CardHeader,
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
  DialogContent
} from '@fluentui/react-components'
import {
  DataPie24Regular,
  Money24Regular,
  ArrowDownload24Regular,
  TargetArrow24Regular,
  BrainCircuit24Regular
} from '@fluentui/react-icons'
import {
  BarChart,
  Bar,
  XAxis,
  YAxis,
  Tooltip as RechartsTooltip,
  ResponsiveContainer,
  PieChart,
  Pie,
  Cell,
  Legend
} from 'recharts'
import PageHeader from '@/components/shared/PageHeader'
import { useNavigate } from 'react-router-dom'
import { useCycleContext } from '@/context/CycleContext'

const COLORS = ['#742774', '#A4267C', '#5B5FC7', '#D1347E', '#0078D4']

const DEPT_COMPARISON = [
  { department: 'Applications', baseline: 1240, proposed: 1390 },
  { department: 'Infrastructure', baseline: 1850, proposed: 1980 },
  { department: 'InfoSec', baseline: 620, proposed: 710 },
  { department: 'Data & Analytics', baseline: 410, proposed: 480 },
  { department: 'Digital Channels', baseline: 700, proposed: 740 }
]

const EXPENSE_CATEGORIES = [
  { name: 'Software Licenses & SaaS', value: 48 },
  { name: 'Annual Maintenance (AMC)', value: 27 },
  { name: 'Cloud Infrastructure', value: 15 },
  { name: 'Hardware Support', value: 10 }
]

export default function GroupDirectorPortal() {
  const navigate = useNavigate()
  const { selectedCycleId } = useCycleContext()
  const [budgetCeiling, setBudgetCeiling] = useState('5.0')
  const [isCeilingDialogOpen, setIsCeilingDialogOpen] = useState(false)
  const [ceilingSaved, setCeilingSaved] = useState(false)

  const handleSaveCeiling = () => {
    setCeilingSaved(true)
    setIsCeilingDialogOpen(false)
  }

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 24 }}>
      <PageHeader
        title="Group Executive OPEX Oversight"
        subtitle="Strategic Technology OPEX Portfolio • Consolidated Departmental Growth, Scenarios & ROI Analysis"
        actions={
          <div style={{ display: 'flex', gap: 12 }}>
            <Dialog open={isCeilingDialogOpen} onOpenChange={(_, data) => setIsCeilingDialogOpen(data.open)}>
              <DialogTrigger disableButtonEnhancement>
                <Button appearance="primary" icon={<TargetArrow24Regular />}>
                  Set Executive Budget Ceiling
                </Button>
              </DialogTrigger>
              <DialogSurface>
                <DialogBody>
                  <DialogTitle>Set Group OPEX Financial Ceiling</DialogTitle>
                  <DialogContent style={{ display: 'flex', flexDirection: 'column', gap: 16 }}>
                    <Caption1 style={{ color: '#616161' }}>
                      Define executive financial threshold for the FY2027 OPEX cycle. Commercial Services will use this parameter to drive optimization scenarios.
                    </Caption1>
                    <div style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
                      <span style={{ fontWeight: 600 }}>KES</span>
                      <Input
                        type="number"
                        value={budgetCeiling}
                        onChange={(_, d) => setBudgetCeiling(d.value)}
                        style={{ width: 120 }}
                      />
                      <span>Billion</span>
                    </div>
                  </DialogContent>
                  <DialogActions>
                    <Button appearance="subtle" onClick={() => setIsCeilingDialogOpen(false)}>Cancel</Button>
                    <Button appearance="primary" onClick={handleSaveCeiling}>Apply Financial Ceiling</Button>
                  </DialogActions>
                </DialogBody>
              </DialogSurface>
            </Dialog>

            <Button
              appearance="outline"
              icon={<ArrowDownload24Regular />}
              onClick={() => alert('Exporting Executive Pack (PPTX & Master Excel)...')}
            >
              Export Management Pack
            </Button>
          </div>
        }
      />

      {/* Strategic KPI Row */}
      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(240px, 1fr))', gap: 16 }}>
        <Card style={{ backgroundColor: '#FFFFFF', padding: 18, borderRadius: 10, border: '1px solid #EDEBE9' }}>
          <Caption1 style={{ color: '#616161' }}>Consolidated OPEX (Proposed)</Caption1>
          <Title3 style={{ color: '#742774', margin: '4px 0', display: 'block' }}>KES 5.30B</Title3>
          <Caption1 style={{ color: '#D83B01' }}>+9.9% YoY growth over FY2026</Caption1>
        </Card>

        <Card style={{ backgroundColor: '#FFFFFF', padding: 18, borderRadius: 10, border: '1px solid #EDEBE9' }}>
          <Caption1 style={{ color: '#616161' }}>Executive Budget Ceiling</Caption1>
          <Title3 style={{ color: '#242424', margin: '4px 0', display: 'block' }}>KES {budgetCeiling}B</Title3>
          <Caption1 style={{ color: '#D83B01' }}>Variance: KES {(5.30 - parseFloat(budgetCeiling || '5')).toFixed(2)}B above ceiling</Caption1>
        </Card>

        <Card style={{ backgroundColor: '#FFFFFF', padding: 18, borderRadius: 10, border: '1px solid #EDEBE9' }}>
          <Caption1 style={{ color: '#616161' }}>Target Reduction Opportunities</Caption1>
          <Title3 style={{ color: '#107C41', margin: '4px 0', display: 'block' }}>KES 340M</Title3>
          <Caption1 style={{ color: '#107C41' }}>6-metric engine identified savings</Caption1>
        </Card>

        <Card style={{ backgroundColor: '#FFFFFF', padding: 18, borderRadius: 10, border: '1px solid #EDEBE9' }}>
          <Caption1 style={{ color: '#616161' }}>Average Proposal ROI</Caption1>
          <Title3 style={{ color: '#742774', margin: '4px 0', display: 'block' }}>1.8x</Title3>
          <Caption1 style={{ color: '#616161' }}>Across 18 new departmental proposals</Caption1>
        </Card>
      </div>

      {/* AI Strategic Advisory Card */}
      <Card style={{ backgroundColor: '#FFFFFF', padding: 20, borderRadius: 12, border: '1px solid #EDEBE9', borderLeft: '4px solid #742774' }}>
        <div style={{ display: 'flex', gap: 16, alignItems: 'flex-start' }}>
          <BrainCircuit24Regular style={{ color: '#742774', fontSize: 32, flexShrink: 0 }} />
          <div style={{ flex: 1 }}>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
              <Subtitle1 style={{ color: '#242424', fontWeight: 600 }}>AI Strategic OPEX Optimization Advisory</Subtitle1>
              <Badge appearance="tint" style={{ backgroundColor: '#F4EBF7', color: '#742774' }}>Advisory Only</Badge>
            </div>
            <p style={{ fontSize: 13, color: '#424242', marginTop: 8, lineHeight: 1.5 }}>
              The consolidated OPEX request of <strong>KES 5.30B</strong> exceeds the FY2027 ceiling by <strong>KES 300M</strong>. The primary cost drivers are Infrastructure Cloud migration (+14%) and Applications SaaS renewals (+8.5% CPI + FX impact on USD-billed services). Recommended actions:
            </p>
            <ul style={{ fontSize: 13, color: '#424242', paddingLeft: 20, margin: '8px 0', lineHeight: 1.6 }}>
              <li><strong>USD FX Hedging:</strong> Negotiate local billing currency for 4 tier-1 SaaS contracts to eliminate foreign exchange volatility.</li>
              <li><strong>Duplicate License Pruning:</strong> 2 redundant observability tools identified across Applications and Infrastructure (estimated annual saving: KES 42M).</li>
              <li><strong>Challenge Scenario Trigger:</strong> Initiate Stage 3 with an automated 5% challenge across non-contractual recurring lines.</li>
            </ul>
            <Button
              appearance="subtle"
              style={{ color: '#742774', padding: 0, marginTop: 4, fontWeight: 600 }}
              onClick={() => navigate(`/cycles/${selectedCycleId}/scenarios`)}
            >
              Review Optimization Scenarios & Appeals →
            </Button>
          </div>
        </div>
      </Card>

      {/* Charts Grid */}
      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(400px, 1fr))', gap: 20 }}>
        {/* Department Comparison Chart */}
        <Card style={{ backgroundColor: '#FFFFFF', padding: 20, borderRadius: 12, border: '1px solid #EDEBE9' }}>
          <Subtitle2 style={{ color: '#242424', marginBottom: 16 }}>Departmental OPEX Baseline vs Proposed (KES M)</Subtitle2>
          <ResponsiveContainer width="100%" height={260}>
            <BarChart data={DEPT_COMPARISON}>
              <XAxis dataKey="department" stroke="#616161" fontSize={11} />
              <YAxis stroke="#616161" fontSize={11} />
              <RechartsTooltip />
              <Legend />
              <Bar dataKey="baseline" name="FY2026 Baseline" fill="#A4267C" radius={[4, 4, 0, 0]} />
              <Bar dataKey="proposed" name="FY2027 Proposed" fill="#742774" radius={[4, 4, 0, 0]} />
            </BarChart>
          </ResponsiveContainer>
        </Card>

        {/* Expense Category Distribution */}
        <Card style={{ backgroundColor: '#FFFFFF', padding: 20, borderRadius: 12, border: '1px solid #EDEBE9' }}>
          <Subtitle2 style={{ color: '#242424', marginBottom: 16 }}>Expenditure by Cost Nature (%)</Subtitle2>
          <ResponsiveContainer width="100%" height={260}>
            <PieChart>
              <Pie
                data={EXPENSE_CATEGORIES}
                cx="50%"
                cy="50%"
                innerRadius={60}
                outerRadius={90}
                paddingAngle={4}
                dataKey="value"
              >
                {EXPENSE_CATEGORIES.map((_, index) => (
                  <Cell key={`cell-${index}`} fill={COLORS[index % COLORS.length]} />
                ))}
              </Pie>
              <RechartsTooltip />
              <Legend />
            </PieChart>
          </ResponsiveContainer>
        </Card>
      </div>
    </div>
  )
}
