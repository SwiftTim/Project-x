import React from 'react'
import {
  Card,
  CardHeader,
  Subtitle1,
  Subtitle2,
  Caption1,
  Title3,
  Badge,
  ProgressBar,
  Button
} from '@fluentui/react-components'
import {
  Money24Regular,
  BuildingBank24Regular,
  PeopleTeam24Regular,
  CheckmarkCircle24Regular,
  ArrowDownload24Regular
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
import { useCycleDashboard } from '@/hooks/useCycles'

const COLORS = ['#004C97', '#E8B84B', '#00A389', '#E06D53', '#8B5CF6']

export default function DashboardPage() {
  const { data: dashboard, isLoading } = useCycleDashboard('1')

  // Demo fallback data if API is starting up
  const data: any = dashboard ?? {
    totalKes: 6850000000, // 6.85 Billion KES
    totalLines: 214,
    validatedLines: 182,
    pendingValidationLines: 32,
    byDepartment: [
      { departmentName: 'IT Operations & Infrastructure', totalKes: 2450000000 },
      { departmentName: 'Core Banking & Enterprise Apps', totalKes: 1980000000 },
      { departmentName: 'Digital Financial Services', totalKes: 1120000000 },
      { departmentName: 'Cybersecurity & Governance', totalKes: 780000000 },
      { departmentName: 'Data & Analytics (DMO)', totalKes: 520000000 }
    ],
    byCurrency: [
      { currency: 'KES', nativeTotal: 4100000000, kesEquivalent: 4100000000 },
      { currency: 'USD', nativeTotal: 18000000, kesEquivalent: 2340000000 },
      { currency: 'EUR', nativeTotal: 2880000, kesEquivalent: 410000000 }
    ],
    byVendor: [
      { vendorName: 'Microsoft Ireland Operations', totalKes: 1420000000, serviceCount: 6 },
      { vendorName: 'Oracle Corporation', totalKes: 1150000000, serviceCount: 4 },
      { vendorName: 'SAP Africa Ltd', totalKes: 890000000, serviceCount: 3 },
      { vendorName: 'Safaricom PLC', totalKes: 640000000, serviceCount: 5 },
      { vendorName: 'IBM Global Services', totalKes: 480000000, serviceCount: 2 }
    ],
    growthDrivers: [
      { driverName: 'Contract Indexation / Planning CPI (3%)', amountKes: 185000000, percentage: 2.7 },
      { driverName: 'New Discretionary Additions', amountKes: 620000000, percentage: 9.1 },
      { driverName: 'FX Rate Movement (USD/EUR)', amountKes: 210000000, percentage: 3.1 },
      { driverName: 'Licence & User Count Expansion', amountKes: 340000000, percentage: 5.0 }
    ]
  }

  const formatKes = (val: number) => {
    if (val >= 1000000000) return `KES ${(val / 1000000000).toFixed(2)}B`
    if (val >= 1000000) return `KES ${(val / 1000000).toFixed(1)}M`
    return `KES ${val.toLocaleString()}`
  }

  const validationProgress = (data.validatedLines / (data.totalLines || 1))

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 24 }}>
      <PageHeader
        title="FY2027 OPEX Budget Executive Dashboard"
        subtitle="Consolidated Technology & Operations Portfolio • Baseline Year: 2026"
        actions={
          <div style={{ display: 'flex', gap: 12 }}>
            <Button icon={<ArrowDownload24Regular />} appearance="outline">
              Download Management Pack (.pptx)
            </Button>
            <Button icon={<ArrowDownload24Regular />} appearance="primary" style={{ backgroundColor: '#004C97' }}>
              Export Master Budget (.xlsx)
            </Button>
          </div>
        }
      />

      {/* KPI Cards Row */}
      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(4, 1fr)', gap: 16 }}>
        <Card style={{ borderLeft: '4px solid #004C97' }}>
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
            <Caption1 style={{ color: '#666' }}>TOTAL OPEX BUDGET (KES)</Caption1>
            <Money24Regular style={{ color: '#004C97' }} />
          </div>
          <Title3 style={{ color: '#002B54', marginTop: 8 }}>{formatKes(data.totalKes)}</Title3>
          <div style={{ display: 'flex', alignItems: 'center', gap: 8, marginTop: 4 }}>
            <Badge appearance="tint" color="warning">+19.9% YoY</Badge>
            <Caption1 style={{ color: '#777' }}>Target Ceiling: KES 4.0B</Caption1>
          </div>
        </Card>

        <Card style={{ borderLeft: '4px solid #E8B84B' }}>
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
            <Caption1 style={{ color: '#666' }}>ACTIVE VENDORS</Caption1>
            <BuildingBank24Regular style={{ color: '#E8B84B' }} />
          </div>
          <Title3 style={{ color: '#002B54', marginTop: 8 }}>208 Vendors</Title3>
          <div style={{ display: 'flex', alignItems: 'center', gap: 8, marginTop: 4 }}>
            <Badge appearance="tint" color="informative">214 Cost Lines</Badge>
            <Caption1 style={{ color: '#777' }}>98% linked to SAP</Caption1>
          </div>
        </Card>

        <Card style={{ borderLeft: '4px solid #00A389' }}>
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
            <Caption1 style={{ color: '#666' }}>FINANCE ASSURANCE GATE</Caption1>
            <CheckmarkCircle24Regular style={{ color: '#00A389' }} />
          </div>
          <Title3 style={{ color: '#002B54', marginTop: 8 }}>
            {((data.validatedLines / (data.totalLines || 1)) * 100).toFixed(0)}% Validated
          </Title3>
          <div style={{ marginTop: 8 }}>
            <ProgressBar value={validationProgress} color="success" />
            <Caption1 style={{ color: '#777', display: 'block', marginTop: 4 }}>
              {data.validatedLines} of {data.totalLines} lines verified by Finance Resource
            </Caption1>
          </div>
        </Card>

        <Card style={{ borderLeft: '4px solid #8B5CF6' }}>
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
            <Caption1 style={{ color: '#666' }}>PARTICIPATING DEPARTMENTS</Caption1>
            <PeopleTeam24Regular style={{ color: '#8B5CF6' }} />
          </div>
          <Title3 style={{ color: '#002B54', marginTop: 8 }}>15 Departments</Title3>
          <div style={{ display: 'flex', alignItems: 'center', gap: 8, marginTop: 4 }}>
            <Badge appearance="tint" color="success">14 Submitted</Badge>
            <Caption1 style={{ color: '#777' }}>Stage 2 in progress</Caption1>
          </div>
        </Card>
      </div>

      {/* Visual Analytics Charts */}
      <div style={{ display: 'grid', gridTemplateColumns: '2fr 1fr', gap: 20 }}>
        {/* Department Spend Breakdown Bar Chart */}
        <Card style={{ padding: 20 }}>
          <Subtitle1 style={{ color: '#002B54', marginBottom: 16 }}>Spend by Technology & Operations Department</Subtitle1>
          <div style={{ height: 280 }}>
            <ResponsiveContainer width="100%" height="100%">
              <BarChart data={data.byDepartment} layout="vertical" margin={{ top: 5, right: 30, left: 120, bottom: 5 }}>
                <XAxis type="number" tickFormatter={(val) => `${(val / 1000000000).toFixed(1)}B`} />
                <YAxis dataKey="departmentName" type="category" width={140} tick={{ fontSize: 12 }} />
                <RechartsTooltip formatter={(val: number) => [formatKes(val), 'Total KES']} />
                <Bar dataKey="totalKes" fill="#004C97" radius={[0, 4, 4, 0]} />
              </BarChart>
            </ResponsiveContainer>
          </div>
        </Card>

        {/* Currency Split Pie Chart */}
        <Card style={{ padding: 20 }}>
          <Subtitle1 style={{ color: '#002B54', marginBottom: 16 }}>Currency Exposure (FX)</Subtitle1>
          <div style={{ height: 280 }}>
            <ResponsiveContainer width="100%" height="100%">
              <PieChart>
                <Pie
                  data={data.byCurrency}
                  dataKey="kesEquivalent"
                  nameKey="currency"
                  cx="50%"
                  cy="50%"
                  outerRadius={80}
                  label={(entry) => `${entry.currency} (${((entry.kesEquivalent / data.totalKes) * 100).toFixed(0)}%)`}
                >
                  {data.byCurrency.map((entry: any, index: number) => (
                    <Cell key={`cell-${index}`} fill={COLORS[index % COLORS.length]} />
                  ))}
                </Pie>
                <Legend />
                <RechartsTooltip formatter={(val: number) => [formatKes(val), 'KES Equivalent']} />
              </PieChart>
            </ResponsiveContainer>
          </div>
        </Card>
      </div>

      {/* Growth Drivers & Top Vendors */}
      <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 20 }}>
        {/* YoY Growth Drivers Bridge */}
        <Card style={{ padding: 20 }}>
          <Subtitle1 style={{ color: '#002B54', marginBottom: 12 }}>YoY Growth Drivers Bridge</Subtitle1>
          <Caption1 style={{ color: '#666', marginBottom: 16, display: 'block' }}>
            Explains movement from 2026 baseline budget to FY2027 initial submissions.
          </Caption1>
          <div style={{ display: 'flex', flexDirection: 'column', gap: 14 }}>
            {data.growthDrivers.map((driver: any, idx: number) => (
              <div key={idx} style={{ display: 'flex', flexDirection: 'column', gap: 4 }}>
                <div style={{ display: 'flex', justifyContent: 'space-between', fontSize: 13 }}>
                  <span style={{ fontWeight: 500 }}>{driver.driverName}</span>
                  <span style={{ fontWeight: 600, color: '#004C97' }}>+{formatKes(driver.amountKes)} ({driver.percentage}%)</span>
                </div>
                <ProgressBar value={driver.percentage / 15} color={idx === 1 ? 'error' : 'brand'} />
              </div>
            ))}
          </div>
        </Card>

        {/* Top 5 Strategic Tech Vendors */}
        <Card style={{ padding: 20 }}>
          <Subtitle1 style={{ color: '#002B54', marginBottom: 12 }}>Top Strategic IT Vendors</Subtitle1>
          <Caption1 style={{ color: '#666', marginBottom: 16, display: 'block' }}>
            Largest vendor exposures by total contract value in KES.
          </Caption1>
          <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: 13 }}>
            <thead>
              <tr style={{ borderBottom: '2px solid #E0E4E8', textAlign: 'left', color: '#666' }}>
                <th style={{ padding: '8px 4px' }}>Vendor</th>
                <th style={{ padding: '8px 4px', textAlign: 'center' }}>Services</th>
                <th style={{ padding: '8px 4px', textAlign: 'right' }}>Total (KES)</th>
              </tr>
            </thead>
            <tbody>
              {data.byVendor.map((v: any, i: number) => (
                <tr key={i} style={{ borderBottom: '1px solid #F0F2F5' }}>
                  <td style={{ padding: '10px 4px', fontWeight: 500 }}>{v.vendorName}</td>
                  <td style={{ padding: '10px 4px', textAlign: 'center' }}>
                    <Badge appearance="tint" color="informative">{v.serviceCount}</Badge>
                  </td>
                  <td style={{ padding: '10px 4px', textAlign: 'right', fontWeight: 600, color: '#002B54' }}>
                    {formatKes(v.totalKes)}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </Card>
      </div>
    </div>
  )
}
