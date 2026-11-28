import React, { useState } from 'react'
import {
  Card,
  Subtitle1,
  Subtitle2,
  Caption1,
  Input,
  Button,
  Badge,
  Dialog,
  DialogTrigger,
  DialogSurface,
  DialogTitle,
  DialogBody,
  DialogActions,
  DialogContent,
  Field
} from '@fluentui/react-components'
import {
  Search24Regular,
  Add24Regular,
  BuildingBank24Regular,
  Dismiss24Regular
} from '@fluentui/react-icons'
import PageHeader from '@/components/shared/PageHeader'
import { useVendors } from '@/hooks/useVendors'

export default function VendorRegisterPage() {
  const [searchTerm, setSearchTerm] = useState('')
  const [isAddOpen, setIsAddOpen] = useState(false)
  const [newVendorName, setNewVendorName] = useState('')
  const [newCountry, setNewCountry] = useState('Kenya')
  const [newSapNumber, setNewSapNumber] = useState('')

  const { data: vendorData, isLoading } = useVendors()

  // Demo fallback
  const rawVendors = Array.isArray(vendorData) ? vendorData : (vendorData as any)?.items
  const vendors: any[] = rawVendors?.length ? rawVendors : [
    {
      id: 1,
      vendorName: 'Microsoft Ireland Operations Limited',
      sapVendorNumber: '1000452',
      country: 'Ireland',
      status: 'Active',
      serviceCount: 6,
      services: [
        { id: 101, serviceName: 'Microsoft 365 E5 Enterprise Licences', category: 'Productivity & Collaboration', shortDescription: 'Core enterprise cloud suite, Exchange Online, Teams, and Defender' },
        { id: 102, serviceName: 'Azure Cloud Infrastructure Consumption', category: 'Cloud Infrastructure', shortDescription: 'Production and DR cloud hosting for DFS and Analytics' }
      ]
    },
    {
      id: 2,
      vendorName: 'Oracle Corporation Kenya Ltd',
      sapVendorNumber: '1000889',
      country: 'Kenya',
      status: 'Active',
      serviceCount: 4,
      services: [
        { id: 201, serviceName: 'Oracle Exadata Database Maintenance (AMC)', category: 'Core Infrastructure', shortDescription: 'Hardware and software support for mission-critical core banking databases' }
      ]
    },
    {
      id: 3,
      vendorName: 'Safaricom PLC',
      sapVendorNumber: '1000120',
      country: 'Kenya',
      status: 'Active',
      serviceCount: 5,
      services: [
        { id: 301, serviceName: 'Corporate Dedicated Internet & MPLS WAN', category: 'Telecommunications', shortDescription: 'Primary branch connectivity, ATM data lines, and internet breakouts' },
        { id: 302, serviceName: 'Bulk SMS Gateway & USSD Banking', category: 'Digital Channels', shortDescription: 'OTP delivery, transactional alert notifications, and USSD mobile banking' }
      ]
    },
    {
      id: 4,
      vendorName: 'Finastra International Banking Systems',
      sapVendorNumber: '1002341',
      country: 'United Kingdom',
      status: 'Active',
      serviceCount: 3,
      services: [
        { id: 401, serviceName: 'Trade Finance & Lending Solution Maintenance', category: 'Core Banking', shortDescription: 'Enterprise trade innovation platform support and regulatory patch updates' }
      ]
    }
  ]

  const filtered = vendors.filter((v: any) =>
    v.vendorName.toLowerCase().includes(searchTerm.toLowerCase()) ||
    (v.sapVendorNumber && v.sapVendorNumber.toLowerCase().includes(searchTerm.toLowerCase()))
  )

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 20 }}>
      <PageHeader
        title="Vendor & Service Register"
        subtitle="Authoritative catalogue of vendors and distinct recurring OPEX services across NCBA."
        actions={
          <Button
            appearance="primary"
            icon={<Add24Regular />}
            style={{ backgroundColor: '#004C97' }}
            onClick={() => setIsAddOpen(true)}
          >
            Add New Vendor
          </Button>
        }
      />

      {/* Filter / Search Bar */}
      <div style={{ display: 'flex', gap: 16, backgroundColor: '#ffffff', padding: 14, borderRadius: 6, border: '1px solid #E0E4E8' }}>
        <Input
          contentBefore={<Search24Regular />}
          placeholder="Search by vendor name or SAP vendor number..."
          value={searchTerm}
          onChange={(e) => setSearchTerm(e.target.value)}
          style={{ width: 400 }}
        />
        <div style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
          <Badge appearance="tint" color="informative">Total: {filtered.length} Vendors</Badge>
        </div>
      </div>

      {/* Vendor Cards List */}
      <div style={{ display: 'flex', flexDirection: 'column', gap: 16 }}>
        {filtered.map((vendor: any) => (
          <Card key={vendor.id} style={{ padding: 20 }}>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start' }}>
              <div>
                <div style={{ display: 'flex', alignItems: 'center', gap: 12 }}>
                  <BuildingBank24Regular style={{ color: '#004C97' }} />
                  <Subtitle1 style={{ color: '#002B54', fontWeight: 600 }}>{vendor.vendorName}</Subtitle1>
                  <Badge appearance="tint" color={vendor.status === 'Active' ? 'success' : 'warning'}>
                    {vendor.status}
                  </Badge>
                </div>
                <div style={{ display: 'flex', gap: 20, marginTop: 6, fontSize: 13, color: '#666' }}>
                  <span>SAP Vendor #: <strong>{vendor.sapVendorNumber || 'Pending Master Data'}</strong></span>
                  <span>Country / Tax Residency: <strong>{vendor.country}</strong></span>
                  <span>Active Services: <strong>{vendor.serviceCount}</strong></span>
                </div>
              </div>
            </div>

            {/* Linked Services Table */}
            <div style={{ marginTop: 16, borderTop: '1px solid #F0F2F5', paddingTop: 12 }}>
              <Caption1 style={{ color: '#888', textTransform: 'uppercase', letterSpacing: '0.5px' }}>
                Distinct In-Scope Services ({vendor.services?.length ?? 0})
              </Caption1>
              <div style={{ display: 'flex', flexDirection: 'column', gap: 8, marginTop: 8 }}>
                {vendor.services?.map((svc: any) => (
                  <div key={svc.id} style={{ display: 'flex', justifyContent: 'space-between', padding: '8px 12px', background: '#F8FAFC', borderRadius: 4 }}>
                    <div>
                      <span style={{ fontWeight: 600, color: '#002B54', fontSize: 13 }}>{svc.serviceName}</span>
                      <p style={{ margin: '2px 0 0 0', fontSize: 12, color: '#666' }}>{svc.shortDescription}</p>
                    </div>
                    <Badge appearance="tint" color="informative" style={{ alignSelf: 'center' }}>
                      {svc.category}
                    </Badge>
                  </div>
                ))}
              </div>
            </div>
          </Card>
        ))}
      </div>

      {/* Add Vendor Dialog */}
      <Dialog open={isAddOpen} onOpenChange={(_, d) => setIsAddOpen(d.open)}>
        <DialogSurface>
          <DialogBody>
            <DialogTitle>Add New Vendor</DialogTitle>
            <DialogContent style={{ display: 'flex', flexDirection: 'column', gap: 14, marginTop: 14 }}>
              <Field label="Vendor Legal Name" required>
                <Input value={newVendorName} onChange={(e) => setNewVendorName(e.target.value)} placeholder="e.g. Cisco Systems International" />
              </Field>
              <Field label="Country of Tax Residency" required>
                <Input value={newCountry} onChange={(e) => setNewCountry(e.target.value)} placeholder="e.g. Kenya, Ireland, USA" />
              </Field>
              <Field label="SAP Vendor Number (leave blank if pending master data)">
                <Input value={newSapNumber} onChange={(e) => setNewSapNumber(e.target.value)} placeholder="e.g. 1004523" />
              </Field>
            </DialogContent>
            <DialogActions>
              <Button appearance="secondary" onClick={() => setIsAddOpen(false)}>Cancel</Button>
              <Button appearance="primary" style={{ backgroundColor: '#004C97' }} onClick={() => setIsAddOpen(false)}>Save Vendor</Button>
            </DialogActions>
          </DialogBody>
        </DialogSurface>
      </Dialog>
    </div>
  )
}
