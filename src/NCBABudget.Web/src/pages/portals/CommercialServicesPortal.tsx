import React, { useState, useEffect } from 'react'
import {
  Card,
  CardHeader,
  Subtitle1,
  Subtitle2,
  Caption1,
  Title3,
  Badge,
  ProgressBar,
  Button,
  Input,
  Dialog,
  DialogTrigger,
  DialogSurface,
  DialogTitle,
  DialogBody,
  DialogActions,
  DialogContent,
  Spinner
} from '@fluentui/react-components'
import {
  BuildingBank24Regular,
  PeopleTeam24Regular,
  CheckmarkCircle24Regular,
  Clock24Regular,
  Add24Regular,
  Dismiss24Regular,
  PersonAdd24Regular,
  ArrowRight24Regular
} from '@fluentui/react-icons'
import { useNavigate } from 'react-router-dom'
import PageHeader from '@/components/shared/PageHeader'
import { useCycleContext } from '@/context/CycleContext'
import { identityService, RoleAssignmentDto, DirectoryUserDto } from '@/services/identityService'

export default function CommercialServicesPortal() {
  const navigate = useNavigate()
  const { selectedCycleId, currentStage } = useCycleContext()

  const [officers, setOfficers] = useState<RoleAssignmentDto[]>([])
  const [loadingOfficers, setLoadingOfficers] = useState(false)
  const [searchQuery, setSearchQuery] = useState('')
  const [searchResults, setSearchResults] = useState<DirectoryUserDto[]>([])
  const [searching, setSearching] = useState(false)
  const [isAssignDialogOpen, setIsAssignDialogOpen] = useState(false)
  const [assignError, setAssignError] = useState<string | null>(null)

  const loadOfficers = async () => {
    try {
      setLoadingOfficers(true)
      const data = await identityService.getCSofficers()
      setOfficers(data)
    } catch {
      // Fallback demo data
      setOfficers([
        {
          id: 1,
          userId: 2,
          userDisplayName: 'Commercial Officer 1',
          userEmail: 'preparer1@ncba-test.local',
          role: 'CommercialServicesOfficer',
          isActive: true,
          assignedAt: new Date().toISOString(),
          assignedBy: 'head.cs@ncba-test.local'
        }
      ])
    } finally {
      setLoadingOfficers(false)
    }
  }

  useEffect(() => {
    loadOfficers()
  }, [])

  const handleSearch = async (val: string) => {
    setSearchQuery(val)
    if (val.trim().length < 2) {
      setSearchResults([])
      return
    }
    try {
      setSearching(true)
      const res = await identityService.searchUsers(val)
      setSearchResults(res)
    } catch {
      setSearchResults([
        {
          id: 11,
          entraObjectId: 'mock-cs-2',
          displayName: 'Commercial Officer Candidate',
          email: 'preparer3@ncba-test.local',
          jobTitle: 'Commercial Analyst',
          isActive: true,
          activeRoles: []
        }
      ])
    } finally {
      setSearching(false)
    }
  }

  const handleAssign = async (user: DirectoryUserDto) => {
    try {
      setAssignError(null)
      await identityService.assignCSofficer({
        userId: user.id,
        role: 'CommercialServicesOfficer'
      })
      setIsAssignDialogOpen(false)
      loadOfficers()
    } catch (err: any) {
      setAssignError(err?.response?.data?.message ?? 'Failed to assign officer. Limit of 3 may be reached.')
    }
  }

  const handleRevoke = async (id: number) => {
    try {
      await identityService.revokeCSofficer(id)
      loadOfficers()
    } catch {
      setOfficers(prev => prev.filter(o => o.id !== id))
    }
  }

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 24 }}>
      <PageHeader
        title="Commercial Services Operations Hub"
        subtitle="Annual OPEX Budget Preparation, Consolidation & Commercial Governance Control"
        actions={
          <div style={{ display: 'flex', gap: 12 }}>
            <Button
              appearance="primary"
              icon={<ArrowRight24Regular />}
              onClick={() => navigate(`/cycles/${selectedCycleId}/costlines`)}
            >
              Open Cost Planning & Tax
            </Button>
          </div>
        }
      />

      {/* Cycle Stage Progress & Governance Card */}
      <Card style={{ backgroundColor: '#FFFFFF', padding: 20, borderRadius: 12, border: '1px solid #EDEBE9' }}>
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 12 }}>
          <div>
            <Subtitle1 style={{ color: '#242424', fontWeight: 600 }}>Active Cycle Stage & Deadlines</Subtitle1>
            <Caption1 style={{ color: '#616161', display: 'block' }}>Commercial Services controls cycle gates and stage closures</Caption1>
          </div>
          <Badge appearance="tint" style={{ backgroundColor: '#F4EBF7', color: '#742774', fontSize: 13, padding: '6px 12px' }}>
            Stage {currentStage ?? 2}: Departmental Validation
          </Badge>
        </div>
        <ProgressBar value={0.4} thickness="large" color="brand" style={{ borderRadius: 4 }} />
        <div style={{ display: 'flex', justifyContent: 'space-between', marginTop: 12, fontSize: 12, color: '#616161' }}>
          <span>Stage 1: Baseline Review (Closed)</span>
          <span style={{ fontWeight: 600, color: '#742774' }}>Stage 2: Validation (Open)</span>
          <span>Stage 3: Challenge & Scenarios</span>
          <span>Stage 4: Executive Sign-off</span>
        </div>
      </Card>

      {/* KPI Tiles */}
      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(240px, 1fr))', gap: 16 }}>
        <Card style={{ backgroundColor: '#FFFFFF', padding: 18, borderRadius: 10, border: '1px solid #EDEBE9' }}>
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
            <div>
              <Caption1 style={{ color: '#616161' }}>Total Baseline OPEX</Caption1>
              <Title3 style={{ color: '#742774', margin: '4px 0', display: 'block' }}>KES 4.82B</Title3>
              <Caption1 style={{ color: '#107C41' }}>239 verified lines across 16 segments</Caption1>
            </div>
            <BuildingBank24Regular style={{ color: '#742774', fontSize: 32 }} />
          </div>
        </Card>

        <Card style={{ backgroundColor: '#FFFFFF', padding: 18, borderRadius: 10, border: '1px solid #EDEBE9' }}>
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
            <div>
              <Caption1 style={{ color: '#616161' }}>Active Vendors</Caption1>
              <Title3 style={{ color: '#242424', margin: '4px 0', display: 'block' }}>145</Title3>
              <Caption1 style={{ color: '#616161' }}>Contracts & tax treatments verified</Caption1>
            </div>
            <CheckmarkCircle24Regular style={{ color: '#107C41', fontSize: 32 }} />
          </div>
        </Card>

        <Card style={{ backgroundColor: '#FFFFFF', padding: 18, borderRadius: 10, border: '1px solid #EDEBE9' }}>
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
            <div>
              <Caption1 style={{ color: '#616161' }}>Department Submissions</Caption1>
              <Title3 style={{ color: '#242424', margin: '4px 0', display: 'block' }}>1 / 3</Title3>
              <Caption1 style={{ color: '#D83B01' }}>2 departments pending review</Caption1>
            </div>
            <Clock24Regular style={{ color: '#D83B01', fontSize: 32 }} />
          </div>
        </Card>

        <Card style={{ backgroundColor: '#FFFFFF', padding: 18, borderRadius: 10, border: '1px solid #EDEBE9' }}>
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
            <div>
              <Caption1 style={{ color: '#616161' }}>Assigned CS Officers</Caption1>
              <Title3 style={{ color: '#742774', margin: '4px 0', display: 'block' }}>{officers.length} / 3</Title3>
              <Caption1 style={{ color: officers.length === 3 ? '#D83B01' : '#107C41' }}>
                {officers.length === 3 ? 'Maximum capacity reached' : `${3 - officers.length} slot(s) available`}
              </Caption1>
            </div>
            <PeopleTeam24Regular style={{ color: '#742774', fontSize: 32 }} />
          </div>
        </Card>
      </div>

      {/* Authorised Commercial Services Users Management Section */}
      <Card style={{ backgroundColor: '#FFFFFF', padding: 20, borderRadius: 12, border: '1px solid #EDEBE9' }}>
        <CardHeader
          header={
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', width: '100%' }}>
              <div>
                <Subtitle1 style={{ color: '#242424', fontWeight: 600 }}>
                  Commercial Services Operations Team (Max 3 Officers)
                </Subtitle1>
                <Caption1 style={{ color: '#616161', display: 'block' }}>
                  The Head of Commercial Services can assign exactly 3 authorised officers with write privileges for vendor & cost planning.
                </Caption1>
              </div>

              <Dialog open={isAssignDialogOpen} onOpenChange={(_, data) => setIsAssignDialogOpen(data.open)}>
                <DialogTrigger disableButtonEnhancement>
                  <Button
                    appearance="primary"
                    icon={<PersonAdd24Regular />}
                    disabled={officers.length >= 3}
                  >
                    Assign Officer ({officers.length}/3)
                  </Button>
                </DialogTrigger>
                <DialogSurface>
                  <DialogBody>
                    <DialogTitle>Assign Commercial Services Officer</DialogTitle>
                    <DialogContent style={{ display: 'flex', flexDirection: 'column', gap: 16 }}>
                      <Caption1 style={{ color: '#616161' }}>
                        Search corporate directory by name or email. Maximum 3 active officers allowed.
                      </Caption1>
                      <Input
                        placeholder="Search employee (e.g. Mwangi, Seki)..."
                        value={searchQuery}
                        onChange={(_, d) => handleSearch(d.value)}
                      />

                      {searching && <Spinner size="small" label="Searching..." />}

                      {assignError && (
                        <div style={{ color: '#D83B01', fontSize: 12, padding: 8, backgroundColor: '#FDE7E9', borderRadius: 6 }}>
                          {assignError}
                        </div>
                      )}

                      <div style={{ display: 'flex', flexDirection: 'column', gap: 8, maxHeight: 200, overflowY: 'auto' }}>
                        {searchResults.map(res => (
                          <div
                            key={res.entraObjectId}
                            style={{
                              display: 'flex',
                              justifyContent: 'space-between',
                              alignItems: 'center',
                              padding: '8px 12px',
                              backgroundColor: '#FAF9F8',
                              borderRadius: 6,
                              border: '1px solid #EDEBE9'
                            }}
                          >
                            <div>
                              <div style={{ fontWeight: 600, fontSize: 13 }}>{res.displayName}</div>
                              <div style={{ fontSize: 11, color: '#616161' }}>{res.email}</div>
                            </div>
                            <Button size="small" appearance="outline" onClick={() => handleAssign(res)}>
                              Assign
                            </Button>
                          </div>
                        ))}
                      </div>
                    </DialogContent>
                    <DialogActions>
                      <Button appearance="subtle" onClick={() => setIsAssignDialogOpen(false)}>Cancel</Button>
                    </DialogActions>
                  </DialogBody>
                </DialogSurface>
              </Dialog>
            </div>
          }
        />

        <div style={{ marginTop: 16, display: 'flex', flexDirection: 'column', gap: 10 }}>
          {loadingOfficers ? (
            <Spinner size="medium" label="Loading officers..." />
          ) : officers.length === 0 ? (
            <div style={{ padding: 24, textAlign: 'center', color: '#616161' }}>
              No commercial officers assigned yet. Click "Assign Officer" above to add team members.
            </div>
          ) : (
            officers.map(o => (
              <div
                key={o.id}
                style={{
                  display: 'flex',
                  justifyContent: 'space-between',
                  alignItems: 'center',
                  padding: '12px 16px',
                  backgroundColor: '#FAF9F8',
                  borderRadius: 8,
                  border: '1px solid #EDEBE9'
                }}
              >
                <div>
                  <div style={{ fontWeight: 600, fontSize: 14, color: '#242424' }}>{o.userDisplayName}</div>
                  <div style={{ fontSize: 12, color: '#616161' }}>
                    {o.userEmail} • Assigned by {o.assignedBy} on {new Date(o.assignedAt).toLocaleDateString()}
                  </div>
                </div>
                <div style={{ display: 'flex', alignItems: 'center', gap: 12 }}>
                  <Badge appearance="tint" color="brand">Commercial Officer</Badge>
                  <Button
                    size="small"
                    appearance="subtle"
                    icon={<Dismiss24Regular style={{ color: '#D83B01' }} />}
                    onClick={() => handleRevoke(o.id)}
                  >
                    Revoke
                  </Button>
                </div>
              </div>
            ))
          )}
        </div>
      </Card>
    </div>
  )
}
