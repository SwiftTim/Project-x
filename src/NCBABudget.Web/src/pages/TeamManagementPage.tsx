import { useState, useEffect } from 'react'
import {
  Card,
  CardHeader,
  Subtitle1,
  Caption1,
  Badge,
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
  PersonAdd24Regular,
  Dismiss24Regular,
  PeopleTeam24Regular
} from '@fluentui/react-icons'
import PageHeader from '@/components/shared/PageHeader'
import { useAuthContext } from '@/context/AuthContext'
import { identityService, RoleAssignmentDto, DirectoryUserDto } from '@/services/identityService'

export default function TeamManagementPage() {
  const { user } = useAuthContext()
  const isHeadCS = user?.roles.includes('HeadOfCommercialServices') ?? false

  const [officers, setOfficers] = useState<RoleAssignmentDto[]>([])
  const [loading, setLoading] = useState(false)
  const [searchQuery, setSearchQuery] = useState('')
  const [searchResults, setSearchResults] = useState<DirectoryUserDto[]>([])
  const [searching, setSearching] = useState(false)
  const [isAssignDialogOpen, setIsAssignDialogOpen] = useState(false)
  const [assignError, setAssignError] = useState<string | null>(null)

  const loadOfficers = async () => {
    try {
      setLoading(true)
      const data = await identityService.getCSofficers()
      setOfficers(data)
    } catch {
      setOfficers([])
    } finally {
      setLoading(false)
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
      setSearchResults([])
    } finally {
      setSearching(false)
    }
  }

  const handleAssign = async (candidate: DirectoryUserDto) => {
    try {
      setAssignError(null)
      await identityService.assignCSofficer({
        userId: candidate.id,
        role: 'CommercialServicesOfficer'
      })
      setIsAssignDialogOpen(false)
      setSearchQuery('')
      setSearchResults([])
      loadOfficers()
    } catch (err: any) {
      setAssignError(err?.response?.data?.message ?? 'Failed to assign officer. Maximum of 3 active officers enforced.')
    }
  }

  const handleRevoke = async (assignmentId: number) => {
    try {
      await identityService.revokeCSofficer(assignmentId)
      loadOfficers()
    } catch {
      // Ignore when offline
    }
  }

  if (!isHeadCS) {
    return (
      <div style={{ padding: 32, background: '#FFFFFF', borderRadius: 12, border: '1px solid #EDEBE9', maxWidth: 560, margin: '40px auto', textAlign: 'center' }}>
        <h2 style={{ color: '#242424', marginBottom: 8 }}>Access Restricted</h2>
        <p style={{ color: '#616161', fontSize: 14 }}>
          Only the Head of Commercial Services can manage Commercial Services Officer assignments.
        </p>
      </div>
    )
  }

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 24 }}>
      <PageHeader
        title="Commercial Services Team Management"
        subtitle="Assign and manage up to 3 authorised Commercial Services Officers for budget preparation"
      />

      <Card style={{ backgroundColor: '#FFFFFF', padding: 20, borderRadius: 12, border: '1px solid #EDEBE9' }}>
        <CardHeader
          header={
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', width: '100%' }}>
              <div style={{ display: 'flex', alignItems: 'center', gap: 10 }}>
                <PeopleTeam24Regular style={{ color: '#742774' }} />
                <div>
                  <Subtitle1 style={{ color: '#242424', fontWeight: 600 }}>
                    Authorised CS Officers ({officers.length} / 3)
                  </Subtitle1>
                  <Caption1 style={{ color: '#616161', display: 'block' }}>
                    Server-enforced limit of 3 active Commercial Services Officers
                  </Caption1>
                </div>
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
                        Search directory users by name or email.
                      </Caption1>
                      <Input
                        placeholder="Search by name or email..."
                        value={searchQuery}
                        onChange={(_, d) => handleSearch(d.value)}
                      />

                      {searching && <Spinner size="small" label="Searching..." />}

                      {assignError && (
                        <div style={{ color: '#D83B01', fontSize: 12, padding: 8, backgroundColor: '#FDE7E9', borderRadius: 6 }}>
                          {assignError}
                        </div>
                      )}

                      <div style={{ display: 'flex', flexDirection: 'column', gap: 8, maxHeight: 220, overflowY: 'auto' }}>
                        {searchResults.map(res => (
                          <div
                            key={res.id}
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
          {loading ? (
            <Spinner size="medium" label="Loading officers..." />
          ) : officers.length === 0 ? (
            <div style={{ padding: 24, textAlign: 'center', color: '#616161' }}>
              No commercial officers assigned yet.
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
