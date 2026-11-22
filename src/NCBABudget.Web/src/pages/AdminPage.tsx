import React, { useState } from 'react'
import {
  Card,
  Subtitle1,
  Subtitle2,
  Caption1,
  Input,
  Button,
  Badge,
  Field,
  Tab,
  TabList
} from '@fluentui/react-components'
import {
  Add24Regular,
  Save24Regular,
  PersonAdd24Regular,
  Settings24Regular
} from '@fluentui/react-icons'
import PageHeader from '@/components/shared/PageHeader'

export default function AdminPage() {
  const [selectedTab, setSelectedTab] = useState<'cycle' | 'appointments' | 'tax' | 'fx'>('cycle')

  // Cycle form states
  const [cycleName, setCycleName] = useState('FY2028 OPEX Budget Planning')
  const [budgetYear, setBudgetYear] = useState('2028')
  const [baselineYear, setBaselineYear] = useState('2027')
  const [defaultCpi, setDefaultCpi] = useState('3.0')

  // Appointments demo list
  const appointments = [
    { id: 1, role: 'Finance Resource (Primary)', name: 'Senior Finance Manager', email: 'fin-manager@ncbagroup.com', scope: 'Tax, FX, Vendor#, Cost Centres', status: 'Active' },
    { id: 2, role: 'Commercial Services Preparer 1', name: 'Commercial Analyst 1', email: 'cs-analyst1@ncbagroup.com', scope: 'Full In-Scope Portfolio', status: 'Active' },
    { id: 3, role: 'Commercial Services Preparer 2', name: 'Commercial Analyst 2', email: 'cs-analyst2@ncbagroup.com', scope: 'Full In-Scope Portfolio', status: 'Active' },
    { id: 4, role: 'Tax Rule Steward', name: 'Group Tax Lead', email: 'tax-lead@ncbagroup.com', scope: 'Tax Matrix Master Rules', status: 'Active' }
  ]

  // Tax Matrix reference
  const taxRules = [
    { code: 'VAT-16', country: 'Kenya', desc: 'Kenya Standard VAT (16%)', rate: '16.0%', isWht: 'No', isDta: 'No' },
    { code: 'WHT-5', country: 'Kenya', desc: 'Professional Services Withholding (5%)', rate: '5.0%', isWht: 'Yes', isDta: 'No' },
    { code: 'WHT-20', country: 'Kenya', desc: 'Maintenance / Exported Services Withholding (20%)', rate: '20.0%', isWht: 'Yes', isDta: 'No' },
    { code: 'DTA-UK', country: 'United Kingdom', desc: 'UK Double Taxation Agreement Relief', rate: '0.0%', isWht: 'No', isDta: 'Yes' },
    { code: 'DTA-IRL', country: 'Ireland', desc: 'Ireland Double Taxation Agreement Relief', rate: '0.0%', isWht: 'No', isDta: 'Yes' }
  ]

  // FX Table reference
  const fxRates = [
    { pair: 'USD / KES', rate: '130.00', source: 'NCBA Treasury Planning Rate', date: '2026-10-01' },
    { pair: 'EUR / KES', rate: '142.00', source: 'NCBA Treasury Planning Rate', date: '2026-10-01' },
    { pair: 'GBP / KES', rate: '165.00', source: 'NCBA Treasury Planning Rate', date: '2026-10-01' }
  ]

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 24 }}>
      <PageHeader
        title="Cycle Administration & Governance Console"
        subtitle="Manage planning cycle parameters, appointed roles, approved tax matrices, and FX rate tables."
      />

      <Card style={{ padding: 20 }}>
        <TabList
          selectedValue={selectedTab}
          onTabSelect={(_, data) => setSelectedTab(data.value as any)}
          style={{ marginBottom: 20 }}
        >
          <Tab value="cycle">Cycle Configuration</Tab>
          <Tab value="appointments">Role Appointments & Limits</Tab>
          <Tab value="tax">Approved Tax Matrix</Tab>
          <Tab value="fx">FX Rate Table</Tab>
        </TabList>

        {selectedTab === 'cycle' && (
          <div style={{ display: 'flex', flexDirection: 'column', gap: 16, maxWidth: 600 }}>
            <Field label="Cycle Title" required>
              <Input value={cycleName} onChange={(e) => setCycleName(e.target.value)} />
            </Field>
            <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 16 }}>
              <Field label="Planning Budget Year" required>
                <Input value={budgetYear} onChange={(e) => setBudgetYear(e.target.value)} />
              </Field>
              <Field label="Baseline Budget Year" required>
                <Input value={baselineYear} onChange={(e) => setBaselineYear(e.target.value)} />
              </Field>
            </div>
            <Field label="Default Planning CPI (%) for non-locked contracts" required>
              <Input value={defaultCpi} onChange={(e) => setDefaultCpi(e.target.value)} />
            </Field>
            <div style={{ marginTop: 12 }}>
              <Button appearance="primary" icon={<Save24Regular />} style={{ backgroundColor: '#004C97' }} onClick={() => alert('Cycle parameters saved.')}>
                Save Cycle Settings
              </Button>
            </div>
          </div>
        )}

        {selectedTab === 'appointments' && (
          <div style={{ display: 'flex', flexDirection: 'column', gap: 16 }}>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
              <Caption1 style={{ color: '#666' }}>
                Enforces segregation of duties: Max 2 Finance Resources, Max 3 Commercial Preparers, Max 2 Delegates per Department.
              </Caption1>
              <Button appearance="primary" icon={<PersonAdd24Regular />} style={{ backgroundColor: '#004C97' }} onClick={() => alert('Search corporate Microsoft Entra ID directory...')}>
                Appoint Finance Resource
              </Button>
            </div>
            <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: 13 }}>
              <thead>
                <tr style={{ backgroundColor: '#F0F4F8', textAlign: 'left', color: '#002B54' }}>
                  <th style={{ padding: '10px 8px' }}>Role</th>
                  <th style={{ padding: '10px 8px' }}>Staff Name</th>
                  <th style={{ padding: '10px 8px' }}>Entra ID Email</th>
                  <th style={{ padding: '10px 8px' }}>Scope of Authority</th>
                  <th style={{ padding: '10px 8px', textAlign: 'center' }}>Status</th>
                </tr>
              </thead>
              <tbody>
                {appointments.map((a) => (
                  <tr key={a.id} style={{ borderBottom: '1px solid #E0E4E8' }}>
                    <td style={{ padding: '12px 8px', fontWeight: 600, color: '#002B54' }}>{a.role}</td>
                    <td style={{ padding: '12px 8px' }}>{a.name}</td>
                    <td style={{ padding: '12px 8px', fontFamily: 'monospace' }}>{a.email}</td>
                    <td style={{ padding: '12px 8px', color: '#555' }}>{a.scope}</td>
                    <td style={{ padding: '12px 8px', textAlign: 'center' }}>
                      <Badge appearance="filled" color="success">{a.status}</Badge>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}

        {selectedTab === 'tax' && (
          <div style={{ display: 'flex', flexDirection: 'column', gap: 16 }}>
            <Caption1 style={{ color: '#666' }}>
              Maintained strictly by the Tax Rule Steward with maker-checker approval. Applied deterministically by the calculation engine.
            </Caption1>
            <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: 13 }}>
              <thead>
                <tr style={{ backgroundColor: '#F0F4F8', textAlign: 'left', color: '#002B54' }}>
                  <th style={{ padding: '10px 8px' }}>Code</th>
                  <th style={{ padding: '10px 8px' }}>Country</th>
                  <th style={{ padding: '10px 8px' }}>Description</th>
                  <th style={{ padding: '10px 8px', textAlign: 'right' }}>Tax Rate</th>
                  <th style={{ padding: '10px 8px', textAlign: 'center' }}>Withholding</th>
                  <th style={{ padding: '10px 8px', textAlign: 'center' }}>DTA Treaty</th>
                </tr>
              </thead>
              <tbody>
                {taxRules.map((t, idx) => (
                  <tr key={idx} style={{ borderBottom: '1px solid #E0E4E8' }}>
                    <td style={{ padding: '10px 8px', fontWeight: 600 }}>{t.code}</td>
                    <td style={{ padding: '10px 8px' }}>{t.country}</td>
                    <td style={{ padding: '10px 8px' }}>{t.desc}</td>
                    <td style={{ padding: '10px 8px', textAlign: 'right', fontWeight: 600 }}>{t.rate}</td>
                    <td style={{ padding: '10px 8px', textAlign: 'center' }}>
                      <Badge appearance="tint" color={t.isWht === 'Yes' ? 'warning' : 'informative'}>{t.isWht}</Badge>
                    </td>
                    <td style={{ padding: '10px 8px', textAlign: 'center' }}>
                      <Badge appearance="tint" color={t.isDta === 'Yes' ? 'success' : 'informative'}>{t.isDta}</Badge>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}

        {selectedTab === 'fx' && (
          <div style={{ display: 'flex', flexDirection: 'column', gap: 16 }}>
            <Caption1 style={{ color: '#666' }}>
              Locked planning foreign exchange conversion rates provided by NCBA Treasury.
            </Caption1>
            <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: 13 }}>
              <thead>
                <tr style={{ backgroundColor: '#F0F4F8', textAlign: 'left', color: '#002B54' }}>
                  <th style={{ padding: '10px 8px' }}>Currency Pair</th>
                  <th style={{ padding: '10px 8px', textAlign: 'right' }}>Planning Exchange Rate</th>
                  <th style={{ padding: '10px 8px' }}>Rate Source</th>
                  <th style={{ padding: '10px 8px' }}>Effective Lock Date</th>
                </tr>
              </thead>
              <tbody>
                {fxRates.map((f, idx) => (
                  <tr key={idx} style={{ borderBottom: '1px solid #E0E4E8' }}>
                    <td style={{ padding: '12px 8px', fontWeight: 600, color: '#002B54' }}>{f.pair}</td>
                    <td style={{ padding: '12px 8px', textAlign: 'right', fontWeight: 700, fontFamily: 'monospace' }}>{f.rate}</td>
                    <td style={{ padding: '12px 8px', color: '#555' }}>{f.source}</td>
                    <td style={{ padding: '12px 8px', fontFamily: 'monospace' }}>{f.date}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </Card>
    </div>
  )
}
