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
  PeopleTeam24Regular,
  Lightbulb24Regular,
  CheckmarkCircle24Regular,
  DocumentCheckmark24Regular,
  PersonAdd24Regular,
  Dismiss24Regular,
  Add24Regular
} from '@fluentui/react-icons'
import { useNavigate } from 'react-router-dom'
import PageHeader from '@/components/shared/PageHeader'
import { useAuthContext } from '@/context/AuthContext'
import { useCycleContext } from '@/context/CycleContext'
import { identityService, RoleAssignmentDto, DirectoryUserDto } from '@/services/identityService'

export default function DepartmentPortal() {
  const navigate = useNavigate()
  const { user } = useAuthContext()
  const { selectedCycleId } = useCycleContext()

  const deptId = user?.departmentId ?? 1
  const deptName = user?.departmentName ?? 'Applications Department'
  const isDeptHead = user?.roles.includes('DepartmentHead') ?? false

  const [representatives, setRepresentatives] = useState<RoleAssignmentDto[]>([])
  const [loadingReps, setLoadingReps] = useState(false)
  const [searchQuery, setSearchQuery] = useState('')
  const [searchResults, setSearchResults] = useState<DirectoryUserDto[]>([])
  const [searching, setSearching] = useState(false)
  const [isNominateDialogOpen, setIsNominateDialogOpen] = useState(false)
  const [nominateError, setNominateError] = useState<string | null>(null)

  const loadRepresentatives = async () => {
    try {
      setLoadingReps(true)
      const data = await identityService.getDeptRepresentatives(deptId)
      setRepresentatives(data)
    } catch {
      // Demo fallback
      setRepresentatives([
        {
          id: 101,
          userId: 4,
          userDisplayName: 'Applications Rep 1',
          userEmail: 'delegate.apps@ncba-test.local',
          role: 'DepartmentalRepresentative',
          departmentId: deptId,
          isActive: true,
          assignedAt: new Date().toISOString(),
          assignedBy: 'head.apps@ncba-test.local'
        }
      ])
    } finally {
      setLoadingReps(false)
    }
  }

  useEffect(() => {
    loadRepresentatives()
  }, [deptId])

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
          id: 12,
          entraObjectId: 'mock-rep-2',
          displayName: 'Department Rep Candidate',
          email: 'delegate2.apps@ncba-test.local',
          jobTitle: 'Senior Systems Engineer',
          isActive: true,
          activeRoles: []
        }
      ])
    } finally {
      setSearching(false)
    }
  }

  const handleNominate = async (u: DirectoryUserDto) => {
    try {
      setNominateError(null)
      await identityService.assignDeptRepresentative(deptId, {
        userId: u.id,
        role: 'DepartmentalRepresentative',
        departmentId: deptId
      })
      setIsNominateDialogOpen(false)
      loadRepresentatives()
    } catch (err: any) {
      setNominateError(err?.response?.data?.message ?? 'Failed to nominate representative. Limit of 2 may be reached.')
    }
  }

  const handleRevoke = async (id: number) => {
    try {
      await identityService.revokeDeptRepresentative(deptId, id)
      loadRepresentatives()
    } catch {
      setRepresentatives(prev => prev.filter(r => r.id !== id))
    }
  }

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 24 }}>
      <PageHeader
        title={`${deptName} Budget Portal`}
        subtitle="Departmental Review, Service Validation & New Budget Requirement Proposals"
        actions={
          <div style={{ display: 'flex', gap: 12 }}>
            <Button
              appearance="primary"
              icon={<Add24Regular />}
              onClick={() => navigate(`/cycles/${selectedCycleId}/proposals`)}
            >
              New Proposal / Requirement
            </Button>
            {isDeptHead && (
              <Button
                appearance="outline"
                icon={<DocumentCheckmark24Regular />}
                onClick={() => navigate(`/cycles/${selectedCycleId}/departments/${deptId}`)}
              >
                Sign & Submit Final Department Budget
              </Button>
            )}
          </div>
        }
      />

      {/* Scope Limitation Banner */}
      <div style={{ backgroundColor: '#F4EBF7', border: '1px solid #E5D1EC', borderRadius: 8, padding: '12px 16px', display: 'flex', alignItems: 'center', gap: 12 }}>
        <CheckmarkCircle24Regular style={{ color: '#742774', fontSize: 24 }} />
        <span style={{ fontSize: 13, color: '#242424' }}>
          <strong>Commercial Services Governance:</strong> Department heads and nominated representatives review existing allocated services and draft new requirement proposals. Central pricing, CPI assumptions, and tax treatments remain managed by Commercial Services.
        </span>
      </div>

      {/* Department Summary Cards */}
      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(240px, 1fr))', gap: 16 }}>
        <Card style={{ backgroundColor: '#FFFFFF', padding: 18, borderRadius: 10, border: '1px solid #EDEBE9' }}>
          <Caption1 style={{ color: '#616161' }}>Baseline OPEX Allocation</Caption1>
          <Title3 style={{ color: '#742774', margin: '4px 0', display: 'block' }}>KES 420.5M</Title3>
          <Caption1 style={{ color: '#107C41' }}>28 active vendor contracts mapped</Caption1>
        </Card>

        <Card style={{ backgroundColor: '#FFFFFF', padding: 18, borderRadius: 10, border: '1px solid #EDEBE9' }}>
          <Caption1 style={{ color: '#616161' }}>Proposed New Requirements</Caption1>
          <Title3 style={{ color: '#242424', margin: '4px 0', display: 'block' }}>3 Proposals</Title3>
          <Caption1 style={{ color: '#616161' }}>Total Est. KES 62.8M</Caption1>
        </Card>

        <Card style={{ backgroundColor: '#FFFFFF', padding: 18, borderRadius: 10, border: '1px solid #EDEBE9' }}>
          <Caption1 style={{ color: '#616161' }}>Department Status</Caption1>
          <Title3 style={{ color: '#107C41', margin: '4px 0', display: 'block' }}>In Review</Title3>
          <Caption1 style={{ color: '#616161' }}>Pending Dept Head final submission</Caption1>
        </Card>

        <Card style={{ backgroundColor: '#FFFFFF', padding: 18, borderRadius: 10, border: '1px solid #EDEBE9' }}>
          <Caption1 style={{ color: '#616161' }}>Nominated Representatives</Caption1>
          <Title3 style={{ color: '#742774', margin: '4px 0', display: 'block' }}>{representatives.length} / 2</Title3>
          <Caption1 style={{ color: representatives.length === 2 ? '#D83B01' : '#107C41' }}>
            {representatives.length === 2 ? 'Maximum reached (2/2)' : `${2 - representatives.length} slot available`}
          </Caption1>
        </Card>
      </div>

      {/* Nominated Representatives Management */}
      <Card style={{ backgroundColor: '#FFFFFF', padding: 20, borderRadius: 12, border: '1px solid #EDEBE9' }}>
        <CardHeader
          header={
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', width: '100%' }}>
              <div>
                <Subtitle1 style={{ color: '#242424', fontWeight: 600 }}>
                  Departmental Representatives (Max 2 Allowed)
                </Subtitle1>
                <Caption1 style={{ color: '#616161', display: 'block' }}>
                  Representatives can draft proposals, suggest vendors, and attach architectural diagrams on behalf of {deptName}.
                </Caption1>
              </div>

              {isDeptHead && (
                <Dialog open={isNominateDialogOpen} onOpenChange={(_, data) => setIsNominateDialogOpen(data.open)}>
                  <DialogTrigger disableButtonEnhancement>
                    <Button
                      appearance="primary"
                      icon={<PersonAdd24Regular />}
                      disabled={representatives.length >= 2}
                    >
                      Nominate Representative ({representatives.length}/2)
                    </Button>
                  </DialogTrigger>
                  <DialogSurface>
                    <DialogBody>
                      <DialogTitle>Nominate Department Representative</DialogTitle>
                      <DialogContent style={{ display: 'flex', flexDirection: 'column', gap: 16 }}>
                        <Caption1 style={{ color: '#616161' }}>
                          Search corporate directory. Maximum 2 nominated representatives per department.
                        </Caption1>
                        <Input
                          placeholder="Search colleague..."
                          value={searchQuery}
                          onChange={(_, d) => handleSearch(d.value)}
                        />

                        {searching && <Spinner size="small" label="Searching..." />}

                        {nominateError && (
                          <div style={{ color: '#D83B01', fontSize: 12, padding: 8, backgroundColor: '#FDE7E9', borderRadius: 6 }}>
                            {nominateError}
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
                              <Button size="small" appearance="outline" onClick={() => handleNominate(res)}>
                                Nominate
                              </Button>
                            </div>
                          ))}
                        </div>
                      </DialogContent>
                      <DialogActions>
                        <Button appearance="subtle" onClick={() => setIsNominateDialogOpen(false)}>Cancel</Button>
                      </DialogActions>
                    </DialogBody>
                  </DialogSurface>
                </Dialog>
              )}
            </div>
          }
        />

        <div style={{ marginTop: 16, display: 'flex', flexDirection: 'column', gap: 10 }}>
          {loadingReps ? (
            <Spinner size="medium" label="Loading representatives..." />
          ) : representatives.length === 0 ? (
            <div style={{ padding: 24, textAlign: 'center', color: '#616161' }}>
              No representatives nominated yet. {isDeptHead ? 'Click "Nominate Representative" above to delegate proposal preparation.' : ''}
            </div>
          ) : (
            representatives.map(r => (
              <div
                key={r.id}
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
                  <div style={{ fontWeight: 600, fontSize: 14, color: '#242424' }}>{r.userDisplayName}</div>
                  <div style={{ fontSize: 12, color: '#616161' }}>
                    {r.userEmail} • Nominated by {r.assignedBy}
                  </div>
                </div>
                <div style={{ display: 'flex', alignItems: 'center', gap: 12 }}>
                  <Badge appearance="tint" color="informative">Dept Representative</Badge>
                  {isDeptHead && (
                    <Button
                      size="small"
                      appearance="subtle"
                      icon={<Dismiss24Regular style={{ color: '#D83B01' }} />}
                      onClick={() => handleRevoke(r.id)}
                    >
                      Revoke
                    </Button>
                  )}
                </div>
              </div>
            ))
          )}
        </div>
      </Card>
    </div>
  )
}
