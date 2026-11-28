import React, { useState } from 'react'
import {
  Card,
  Subtitle1,
  Caption1,
  Input,
  Button,
  Badge,
  Select
} from '@fluentui/react-components'
import {
  Search24Regular,
  ArrowDownload24Regular,
  Filter24Regular,
  Edit24Regular
} from '@fluentui/react-icons'
import PageHeader from '@/components/shared/PageHeader'
import { useCostLines } from '@/hooks/useCostLines'

export default function CostLinesPage() {
  const [searchTerm, setSearchTerm] = useState('')
  const [filterStatus, setFilterStatus] = useState<string>('all')

  const { data: costLineData, isLoading } = useCostLines('1')

  // Demo fallback lines matching the concept paper 10-column format
  const rawItems = Array.isArray(costLineData) ? costLineData : (costLineData as any)?.items
  const lines: any[] = rawItems?.length ? rawItems : [
    {
      id: 1,
      vendorName: 'Microsoft Ireland Operations',
      sapVendorNumber: '1000452',
      projectOwner: 'Head of Infrastructure',
      departmentName: 'IT Operations & Infrastructure',
      country: 'Ireland',
      serviceName: 'Microsoft 365 E5 Licences (Annual Subscription)',
      pricingBasis: 'Contracted',
      cpiPct: 0,
      baseCost: 8500000,
      taxTreatmentCode: 'WHT-20 (DTA Treated)',
      taxAmount: 0,
      totalCostInclTax: 8500000,
      currency: 'USD',
      fxRate: 130.0,
      costInKes: 1105000000,
      financeStatus: 'Validated',
      evidenceUrl: 'https://ariba.ncbagroup.com/contracts/M365-2026.pdf'
    },
    {
      id: 2,
      vendorName: 'Oracle Corporation Kenya Ltd',
      sapVendorNumber: '1000889',
      projectOwner: 'Head of Core Banking',
      departmentName: 'Core Banking & Enterprise Apps',
      country: 'Kenya',
      serviceName: 'Oracle Exadata Database Annual Maintenance (AMC)',
      pricingBasis: 'CPI',
      cpiPct: 3.0,
      baseCost: 720000000,
      taxTreatmentCode: 'VAT-16 (Standard)',
      taxAmount: 115200000,
      totalCostInclTax: 835200000,
      currency: 'KES',
      fxRate: 1.0,
      costInKes: 835200000,
      financeStatus: 'Validated',
      evidenceUrl: 'https://ariba.ncbagroup.com/contracts/ORA-2026-AMC.pdf'
    },
    {
      id: 3,
      vendorName: 'Safaricom PLC',
      sapVendorNumber: '1000120',
      projectOwner: 'Head of Digital Channels',
      departmentName: 'Digital Financial Services',
      country: 'Kenya',
      serviceName: 'Bulk SMS Banking & USSD Gateway Delivery',
      pricingBasis: 'CPI',
      cpiPct: 3.0,
      baseCost: 350000000,
      taxTreatmentCode: 'VAT-16 (Standard)',
      taxAmount: 56000000,
      totalCostInclTax: 406000000,
      currency: 'KES',
      fxRate: 1.0,
      costInKes: 406000000,
      financeStatus: 'Pending',
      evidenceUrl: 'https://ariba.ncbagroup.com/pos/PO-889021.pdf'
    },
    {
      id: 4,
      vendorName: 'Finastra International Banking Systems',
      sapVendorNumber: '1002341',
      projectOwner: 'Head of Trade & Lending',
      departmentName: 'Corporate Banking Systems',
      country: 'United Kingdom',
      serviceName: 'Trade Innovation Platform 24/7 Production Support',
      pricingBasis: 'Fixed',
      cpiPct: 0,
      baseCost: 1200000,
      taxTreatmentCode: 'WHT-5 (Professional)',
      taxAmount: 60000,
      totalCostInclTax: 1260000,
      currency: 'EUR',
      fxRate: 142.0,
      costInKes: 178920000,
      financeStatus: 'Pending',
      evidenceUrl: 'https://ariba.ncbagroup.com/contracts/FIN-TI-2026.pdf'
    }
  ]

  const formatKes = (val: number) => {
    if (val >= 1000000000) return `KES ${(val / 1000000000).toFixed(2)}B`
    if (val >= 1000000) return `KES ${(val / 1000000).toFixed(1)}M`
    return `KES ${val.toLocaleString()}`
  }

  const filtered = lines.filter((l: any) => {
    const matchesSearch = l.vendorName.toLowerCase().includes(searchTerm.toLowerCase()) ||
                          l.serviceName.toLowerCase().includes(searchTerm.toLowerCase())
    const matchesStatus = filterStatus === 'all' || l.financeStatus.toLowerCase() === filterStatus.toLowerCase()
    return matchesSearch && matchesStatus
  })

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 20 }}>
      <PageHeader
        title="Cost Planning & Tax Calculation"
        subtitle="10-column master budget workbook • Price basis (CPI/Fixed/Contracted), tax matrix, and KES conversion."
        actions={
          <Button appearance="primary" icon={<ArrowDownload24Regular />} style={{ backgroundColor: '#004C97' }}>
            Export to Excel (.xlsx)
          </Button>
        }
      />

      {/* Filter toolbar */}
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', backgroundColor: '#ffffff', padding: 14, borderRadius: 6, border: '1px solid #E0E4E8' }}>
        <div style={{ display: 'flex', gap: 14, alignItems: 'center' }}>
          <Input
            contentBefore={<Search24Regular />}
            placeholder="Search vendor, service, or owner..."
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
            style={{ width: 340 }}
          />
          <div style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
            <span style={{ fontSize: 13, color: '#666' }}>Finance Status:</span>
            <select
              value={filterStatus}
              onChange={(e) => setFilterStatus(e.target.value)}
              style={{ padding: '6px 10px', borderRadius: 4, border: '1px solid #ccc', fontSize: 13 }}
            >
              <option value="all">All Lines</option>
              <option value="validated">Finance Validated</option>
              <option value="pending">Pending Validation</option>
            </select>
          </div>
        </div>
        <Badge appearance="tint" color="informative">Total: {filtered.length} Cost Lines</Badge>
      </div>

      {/* 10-Column Master Budget Table */}
      <Card style={{ padding: 0, overflowX: 'auto' }}>
        <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: 12, minWidth: 1200 }}>
          <thead>
            <tr style={{ backgroundColor: '#002B54', color: '#ffffff', textAlign: 'left' }}>
              <th style={{ padding: '10px 8px' }}>#</th>
              <th style={{ padding: '10px 8px' }}>Vendor Name</th>
              <th style={{ padding: '10px 8px' }}>Vendor #</th>
              <th style={{ padding: '10px 8px' }}>Project Owner / Dept</th>
              <th style={{ padding: '10px 8px' }}>Country</th>
              <th style={{ padding: '10px 8px', minWidth: 220 }}>Service Description</th>
              <th style={{ padding: '10px 8px', textAlign: 'right' }}>Base Cost</th>
              <th style={{ padding: '10px 8px' }}>Tax Treatment</th>
              <th style={{ padding: '10px 8px', textAlign: 'right' }}>Cost Incl. Tax</th>
              <th style={{ padding: '10px 8px' }}>Curr</th>
              <th style={{ padding: '10px 8px', textAlign: 'right' }}>Cost in KES</th>
              <th style={{ padding: '10px 8px', textAlign: 'center' }}>Finance Gate</th>
            </tr>
          </thead>
          <tbody>
            {filtered.map((line: any, idx: number) => (
              <tr key={line.id} style={{ borderBottom: '1px solid #EBEBEB', backgroundColor: idx % 2 === 0 ? '#FFFFFF' : '#F9FBFC' }}>
                <td style={{ padding: '10px 8px', color: '#888' }}>{idx + 1}</td>
                <td style={{ padding: '10px 8px', fontWeight: 600, color: '#002B54' }}>{line.vendorName}</td>
                <td style={{ padding: '10px 8px', fontFamily: 'monospace' }}>{line.sapVendorNumber}</td>
                <td style={{ padding: '10px 8px' }}>
                  <div style={{ fontWeight: 500 }}>{line.projectOwner}</div>
                  <Caption1 style={{ color: '#777' }}>{line.departmentName}</Caption1>
                </td>
                <td style={{ padding: '10px 8px' }}>{line.country}</td>
                <td style={{ padding: '10px 8px' }}>{line.serviceName}</td>
                <td style={{ padding: '10px 8px', textAlign: 'right', fontFamily: 'monospace' }}>
                  {line.baseCost.toLocaleString()}
                </td>
                <td style={{ padding: '10px 8px' }}>
                  <Badge appearance="tint" color="informative" size="small">
                    {line.taxTreatmentCode}
                  </Badge>
                </td>
                <td style={{ padding: '10px 8px', textAlign: 'right', fontFamily: 'monospace' }}>
                  {line.totalCostInclTax.toLocaleString()}
                </td>
                <td style={{ padding: '10px 8px', fontWeight: 600 }}>{line.currency}</td>
                <td style={{ padding: '10px 8px', textAlign: 'right', fontWeight: 700, color: '#004C97' }}>
                  {formatKes(line.costInKes)}
                </td>
                <td style={{ padding: '10px 8px', textAlign: 'center' }}>
                  <Badge
                    appearance="filled"
                    color={line.financeStatus === 'Validated' ? 'success' : 'warning'}
                    size="small"
                  >
                    {line.financeStatus}
                  </Badge>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </Card>
    </div>
  )
}
