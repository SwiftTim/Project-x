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
import { SEED_VENDORS } from '@/data/seedData'

export default function VendorRegisterPage() {
  const [searchTerm, setSearchTerm] = useState('')
  const [isAddOpen, setIsAddOpen] = useState(false)
  const [newVendorName, setNewVendorName] = useState('')
  const [newCountry, setNewCountry] = useState('Kenya')
  const [newSapNumber, setNewSapNumber] = useState('')

  const { data: vendorData, isLoading } = useVendors()

  // Seeded fallback
  const rawVendors = Array.isArray(vendorData) ? vendorData : (vendorData as any)?.items
  const vendors: any[] = rawVendors?.length ? rawVendors : SEED_VENDORS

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
            style={{ backgroundColor: '#742774' }}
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
                  <BuildingBank24Regular style={{ color: '#742774' }} />
                  <Subtitle1 style={{ color: '#242424', fontWeight: 600 }}>{vendor.vendorName}</Subtitle1>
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
                      <span style={{ fontWeight: 600, color: '#242424', fontSize: 13 }}>{svc.serviceName}</span>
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
              <Button appearance="primary" style={{ backgroundColor: '#742774' }} onClick={() => setIsAddOpen(false)}>Save Vendor</Button>
            </DialogActions>
          </DialogBody>
        </DialogSurface>
      </Dialog>
    </div>
  )
}
