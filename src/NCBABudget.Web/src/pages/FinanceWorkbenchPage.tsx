import React, { useState } from 'react'
import {
  Card,
  Subtitle1,
  Subtitle2,
  Caption1,
  Title3,
  Badge,
  Button,
  Tab,
  TabList,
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
  CheckmarkCircle24Regular,
  QuestionCircle24Regular,
  DocumentCheckmark24Regular,
  Alert24Regular
} from '@fluentui/react-icons'
import PageHeader from '@/components/shared/PageHeader'
import { useFinanceWorkbench } from '@/hooks/useFinanceWorkbench'
import { SEED_FINANCE_WORKBENCH } from '@/data/seedData'

export default function FinanceWorkbenchPage() {
  const [selectedTab, setSelectedTab] = useState<'pending' | 'tax' | 'vendor' | 'fx'>('pending')
  const [isCertModalOpen, setIsCertModalOpen] = useState(false)
  const [isQueryModalOpen, setIsQueryModalOpen] = useState(false)
  const [queryText, setQueryText] = useState('')
  const [selectedLineId, setSelectedLineId] = useState<number | null>(null)

  const { data: wb, isLoading } = useFinanceWorkbench('1')

  // Seeded fallback
  const workbench: any = wb ?? SEED_FINANCE_WORKBENCH

  const handleValidate = (id: number) => {
    alert(`Cost line #${id} verified and marked as Finance Validated.`)
  }

  const handleOpenQuery = (id: number) => {
    setSelectedLineId(id)
    setIsQueryModalOpen(true)
  }

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 24 }}>
      <PageHeader
        title="Finance Resource Validation Workbench"
        subtitle="Mandatory Stage 2 Gate • Dedicated verification queue for tax treatments, FX rates, SAP vendor IDs, and carry-forwards."
        actions={
          <Button
            appearance="primary"
            icon={<DocumentCheckmark24Regular />}
            style={{ backgroundColor: '#00A389' }}
            onClick={() => setIsCertModalOpen(true)}
          >
            Issue Finance Certificate
          </Button>
        }
      />

      {/* KPI Counters */}
      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(4, 1fr)', gap: 16 }}>
        <Card style={{ borderLeft: '4px solid #742774' }}>
          <Caption1 style={{ color: '#666' }}>IN-SCOPE COST LINES</Caption1>
          <Title3 style={{ color: '#242424', marginTop: 4 }}>{workbench.totalLinesInScope}</Title3>
        </Card>
        <Card style={{ borderLeft: '4px solid #00A389' }}>
          <Caption1 style={{ color: '#666' }}>FINANCE VALIDATED</Caption1>
          <Title3 style={{ color: '#00A389', marginTop: 4 }}>{workbench.totalValidated}</Title3>
        </Card>
        <Card style={{ borderLeft: '4px solid #A4267C' }}>
          <Caption1 style={{ color: '#666' }}>PENDING VALIDATION</Caption1>
          <Title3 style={{ color: '#A4267C', marginTop: 4 }}>{workbench.totalPending}</Title3>
        </Card>
        <Card style={{ borderLeft: '4px solid #E06D53' }}>
          <Caption1 style={{ color: '#666' }}>TAX QUERIES OPEN</Caption1>
          <Title3 style={{ color: '#E06D53', marginTop: 4 }}>{workbench.totalQueried}</Title3>
        </Card>
      </div>

      {/* Queue Tabs */}
      <Card style={{ padding: 20 }}>
        <TabList
          selectedValue={selectedTab}
          onTabSelect={(_, data) => setSelectedTab(data.value as any)}
          style={{ marginBottom: 16 }}
        >
          <Tab value="pending">Pending Validation ({workbench.pendingValidation.length})</Tab>
          <Tab value="tax">Tax Review Required ({workbench.taxReviews.length})</Tab>
          <Tab value="vendor">Vendor Number Mismatches ({workbench.vendorMismatches.length})</Tab>
          <Tab value="fx">FX Unconfirmed ({workbench.fxUnconfirmed.length})</Tab>
        </TabList>

        {/* Tab Content Table */}
        <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: 13 }}>
          <thead>
            <tr style={{ backgroundColor: '#F7F3FA', textAlign: 'left', color: '#242424' }}>
              <th style={{ padding: '10px 8px' }}>Line #</th>
              <th style={{ padding: '10px 8px' }}>Service Name</th>
              <th style={{ padding: '10px 8px' }}>Vendor</th>
              <th style={{ padding: '10px 8px' }}>SAP #</th>
              <th style={{ padding: '10px 8px' }}>Tax Rule Applied</th>
              <th style={{ padding: '10px 8px', textAlign: 'right' }}>Cost in KES</th>
              <th style={{ padding: '10px 8px', textAlign: 'center' }}>Actions</th>
            </tr>
          </thead>
          <tbody>
            {(selectedTab === 'pending' ? workbench.pendingValidation :
              selectedTab === 'tax' ? workbench.taxReviews :
              selectedTab === 'vendor' ? workbench.vendorMismatches :
              workbench.fxUnconfirmed).map((item: any) => (
              <tr key={item.costLineId} style={{ borderBottom: '1px solid #E0E4E8' }}>
                <td style={{ padding: '10px 8px', fontWeight: 600 }}>#{item.costLineId}</td>
                <td style={{ padding: '10px 8px' }}>
                  <div style={{ fontWeight: 500, color: '#242424' }}>{item.serviceName}</div>
                  <Caption1 style={{ color: '#777' }}>{item.departmentName}</Caption1>
                </td>
                <td style={{ padding: '10px 8px' }}>{item.vendorName}</td>
                <td style={{ padding: '10px 8px', fontFamily: 'monospace' }}>
                  {item.sapVendorNumber === 'PENDING MASTER DATA' ? (
                    <Badge appearance="tint" color="warning">Pending Master Data</Badge>
                  ) : item.sapVendorNumber}
                </td>
                <td style={{ padding: '10px 8px' }}>
                  <Badge appearance="tint" color={item.hasOpenTaxQuery ? 'danger' : 'informative'}>
                    {item.taxCode}
                  </Badge>
                </td>
                <td style={{ padding: '10px 8px', textAlign: 'right', fontWeight: 600, color: '#742774' }}>
                  KES {item.costInKes.toLocaleString()}
                </td>
                <td style={{ padding: '10px 8px', textAlign: 'center' }}>
                  <div style={{ display: 'flex', gap: 6, justifyContent: 'center' }}>
                    <Button
                      size="small"
                      appearance="primary"
                      icon={<CheckmarkCircle24Regular />}
                      style={{ backgroundColor: '#00A389' }}
                      onClick={() => handleValidate(item.costLineId)}
                    >
                      Validate
                    </Button>
                    <Button
                      size="small"
                      appearance="outline"
                      icon={<QuestionCircle24Regular />}
                      onClick={() => handleOpenQuery(item.costLineId)}
                    >
                      Query Tax
                    </Button>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </Card>

      {/* Finance Certificate Modal */}
      <Dialog open={isCertModalOpen} onOpenChange={(_, d) => setIsCertModalOpen(d.open)}>
        <DialogSurface style={{ maxWidth: 600 }}>
          <DialogBody>
            <DialogTitle>Issue Finance Validation Certificate</DialogTitle>
            <DialogContent style={{ display: 'flex', flexDirection: 'column', gap: 14, marginTop: 12 }}>
              <div style={{ padding: 16, backgroundColor: '#EBF3FC', borderRadius: 6, borderLeft: '4px solid #742774' }}>
                <Subtitle2 style={{ color: '#742774' }}>Certificate NCBA-FIN-2027-STAGE2</Subtitle2>
                <p style={{ fontSize: 13, color: '#333', margin: '8px 0 0 0' }}>
                  "I confirm that vendor master records, tax treatments (VAT, WHT, DTA), currency conversions and prior obligations have been reviewed in accordance with NCBA Finance & Tax policy."
                </p>
              </div>
              <div style={{ fontSize: 13, color: '#555' }}>
                <div>• Coverage: <strong>{((workbench.totalValidated / workbench.totalLinesInScope) * 100).toFixed(0)}%</strong></div>
                <div>• Total Value Assured: <strong>KES 6.85 Billion</strong></div>
                <div>• Appointed Finance Validator: <strong>Senior Finance Manager (appointed by Head of CS)</strong></div>
              </div>
            </DialogContent>
            <DialogActions>
              <Button appearance="secondary" onClick={() => setIsCertModalOpen(false)}>Cancel</Button>
              <Button appearance="primary" style={{ backgroundColor: '#00A389' }} onClick={() => { alert('Certificate issued and signed with Azure AD identity.'); setIsCertModalOpen(false); }}>
                Sign & Issue Certificate
              </Button>
            </DialogActions>
          </DialogBody>
        </DialogSurface>
      </Dialog>

      {/* Query Tax Modal */}
      <Dialog open={isQueryModalOpen} onOpenChange={(_, d) => setIsQueryModalOpen(d.open)}>
        <DialogSurface>
          <DialogBody>
            <DialogTitle>Raise Tax Review Query</DialogTitle>
            <DialogContent style={{ display: 'flex', flexDirection: 'column', gap: 12, marginTop: 10 }}>
              <Caption1 style={{ color: '#666' }}>
                Routes to the Tax Rule Steward. Line remains locked in 'Tax Review' status until answered.
              </Caption1>
              <Field label="Tax Question / Facts to Clarify" required>
                <Textarea value={queryText} onChange={(e) => setQueryText(e.target.value)} placeholder="e.g. Confirm whether software maintenance export qualifies for Double Taxation Agreement 5% or standard 20% WHT under Kenya-Ireland treaty..." rows={4} />
              </Field>
            </DialogContent>
            <DialogActions>
              <Button appearance="secondary" onClick={() => setIsQueryModalOpen(false)}>Cancel</Button>
              <Button appearance="primary" style={{ backgroundColor: '#742774' }} onClick={() => { alert('Tax query dispatched to Tax Steward.'); setIsQueryModalOpen(false); }}>
                Submit Query
              </Button>
            </DialogActions>
          </DialogBody>
        </DialogSurface>
      </Dialog>
    </div>
  )
}
