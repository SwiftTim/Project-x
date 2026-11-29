import React, { useState, useEffect } from 'react'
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
  Select,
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
  PersonAdd24Regular,
  Dismiss24Regular,
  ShieldCheckmark24Regular,
  Search24Regular
} from '@fluentui/react-icons'
import PageHeader from '@/components/shared/PageHeader'
import { identityService, DirectoryUserDto } from '@/services/identityService'

export default function AdminPortal() {
  const [users, setUsers] = useState<DirectoryUserDto[]>([])
  const [loadingUsers, setLoadingUsers] = useState(false)
  const [searchQuery, setSearchQuery] = useState('')
  const [searchResults, setSearchResults] = useState<DirectoryUserDto[]>([])
  const [searching, setSearching] = useState(false)

  const [selectedUser, setSelectedUser] = useState<DirectoryUserDto | null>(null)
  const [selectedRole, setSelectedRole] = useState('CommercialServicesOfficer')
  const [selectedDeptId, setSelectedDeptId] = useState<string>('1')
  const [isAssignDialogOpen, setIsAssignDialogOpen] = useState(false)
  const [errorMsg, setErrorMsg] = useState<string | null>(null)

  const loadUsers = async () => {
    try {
      setLoadingUsers(true)
      const data = await identityService.getAllUsers()
      setUsers(data)
    } catch {
      // Demo fallback
      setUsers([
        {
          id: 1,
          entraObjectId: 'oid-head-cs',
          displayName: 'Head of Commercial Services',
          email: 'head.cs@ncba-test.local',
          jobTitle: 'Head of Commercial Services',
          isActive: true,
          activeRoles: [{ id: 1, userId: 1, userEmail: 'head.cs@ncba-test.local', userDisplayName: 'Head of Commercial Services', role: 'HeadOfCommercialServices', isActive: true, assignedBy: 'system', assignedAt: new Date().toISOString() }]
        },
        {
          id: 2,
          entraObjectId: 'oid-cs-1',
          displayName: 'Commercial Services Officer 1',
          email: 'preparer1@ncba-test.local',
          jobTitle: 'Senior Commercial Analyst',
          isActive: true,
          activeRoles: [{ id: 2, userId: 2, userEmail: 'preparer1@ncba-test.local', userDisplayName: 'Commercial Services Officer 1', role: 'CommercialServicesOfficer', isActive: true, assignedBy: 'head.cs@ncba-test.local', assignedAt: new Date().toISOString() }]
        },
        {
          id: 3,
          entraObjectId: 'oid-head-apps',
          displayName: 'Applications Department Head',
          email: 'head.apps@ncba-test.local',
          jobTitle: 'Head of Applications',
          isActive: true,
          activeRoles: [{ id: 3, userId: 3, userEmail: 'head.apps@ncba-test.local', userDisplayName: 'Applications Department Head', role: 'DepartmentHead', departmentId: 1, departmentName: 'Applications', isActive: true, assignedBy: 'system', assignedAt: new Date().toISOString() }]
        },
        {
          id: 4,
          entraObjectId: 'oid-rep-apps-1',
          displayName: 'Applications Representative',
          email: 'delegate.apps@ncba-test.local',
          jobTitle: 'Lead Software Engineer',
          isActive: true,
          activeRoles: [{ id: 4, userId: 4, userEmail: 'delegate.apps@ncba-test.local', userDisplayName: 'Applications Representative', role: 'DepartmentalRepresentative', departmentId: 1, departmentName: 'Applications', isActive: true, assignedBy: 'head.apps@ncba-test.local', assignedAt: new Date().toISOString() }]
        },
        {
          id: 5,
          entraObjectId: 'oid-group-dir',
          displayName: 'Group Director',
          email: 'group.director@ncba-test.local',
          jobTitle: 'Group Director of IT & Ops',
          isActive: true,
          activeRoles: [{ id: 5, userId: 5, userEmail: 'group.director@ncba-test.local', userDisplayName: 'Group Director', role: 'GroupDirector', isActive: true, assignedBy: 'system', assignedAt: new Date().toISOString() }]
        },
        {
          id: 6,
          entraObjectId: 'oid-sys-admin',
          displayName: 'System Administrator',
          email: 'sysadmin@ncba-test.local',
          jobTitle: 'Identity & Access Lead',
          isActive: true,
          activeRoles: [{ id: 6, userId: 6, userEmail: 'sysadmin@ncba-test.local', userDisplayName: 'System Administrator', role: 'SystemAdministrator', isActive: true, assignedBy: 'system', assignedAt: new Date().toISOString() }]
        }
      ])
    } finally {
      setLoadingUsers(false)
    }
  }

  useEffect(() => {
    loadUsers()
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
          id: 10,
          entraObjectId: 'mock-dir-1',
          displayName: 'Test Candidate (Finance)',
          email: 'candidate.finance@ncba-test.local',
          jobTitle: 'Finance Business Partner',
          isActive: true,
          activeRoles: []
        }
      ])
    } finally {
      setSearching(false)
    }
  }

  const handleAssignRole = async () => {
    if (!selectedUser) return
    try {
      setErrorMsg(null)
      await identityService.adminAssignRole({
        userId: selectedUser.id,
        role: selectedRole,
        departmentId: ['DepartmentHead', 'DepartmentalRepresentative'].includes(selectedRole) ? parseInt(selectedDeptId) : undefined
      })
      setIsAssignDialogOpen(false)
      setSelectedUser(null)
      loadUsers()
    } catch (err: any) {
      setErrorMsg(err?.response?.data?.message ?? 'Failed to assign role. Verification failed.')
    }
  }

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 24 }}>
      <PageHeader
        title="Identity & Access Governance"
        subtitle="Microsoft Entra ID Mapping, Role-Based Access Control & Scope Isolation Administration"
        actions={
          <Dialog open={isAssignDialogOpen} onOpenChange={(_, data) => setIsAssignDialogOpen(data.open)}>
            <DialogTrigger disableButtonEnhancement>
              <Button appearance="primary" icon={<PersonAdd24Regular />}>
                Assign Platform Role
              </Button>
            </DialogTrigger>
            <DialogSurface>
              <DialogBody>
                <DialogTitle>Assign Role to Directory User</DialogTitle>
                <DialogContent style={{ display: 'flex', flexDirection: 'column', gap: 16 }}>
                  <Caption1 style={{ color: '#616161' }}>
                    Select employee from Entra ID directory and map to a platform functional role.
                  </Caption1>

                  <Input
                    placeholder="Search directory user..."
                    value={searchQuery}
                    onChange={(_, d) => handleSearch(d.value)}
                  />

                  {searching && <Spinner size="small" label="Searching..." />}

                  <div style={{ display: 'flex', flexDirection: 'column', gap: 6, maxHeight: 140, overflowY: 'auto' }}>
                    {searchResults.map(u => (
                      <div
                        key={u.entraObjectId}
                        onClick={() => setSelectedUser(u)}
                        style={{
                          padding: '6px 10px',
                          borderRadius: 6,
                          backgroundColor: selectedUser?.entraObjectId === u.entraObjectId ? '#F4EBF7' : '#FAF9F8',
                          border: selectedUser?.entraObjectId === u.entraObjectId ? '1px solid #742774' : '1px solid #EDEBE9',
                          cursor: 'pointer'
                        }}
                      >
                        <div style={{ fontWeight: 600, fontSize: 13 }}>{u.displayName}</div>
                        <div style={{ fontSize: 11, color: '#616161' }}>{u.email}</div>
                      </div>
                    ))}
                  </div>

                  {selectedUser && (
                    <div style={{ padding: 10, backgroundColor: '#FAF9F8', borderRadius: 6, border: '1px solid #EDEBE9' }}>
                      <div style={{ fontSize: 12, fontWeight: 600 }}>Selected: {selectedUser.displayName}</div>
                      <div style={{ fontSize: 11, color: '#616161' }}>{selectedUser.email}</div>
                    </div>
                  )}

                  <div style={{ display: 'flex', flexDirection: 'column', gap: 6 }}>
                    <label style={{ fontSize: 12, fontWeight: 600 }}>Assign Platform Role</label>
                    <select
                      value={selectedRole}
                      onChange={e => setSelectedRole(e.target.value)}
                      style={{ padding: '8px 10px', borderRadius: 6, border: '1px solid #EDEBE9', fontSize: 13 }}
                    >
                      <option value="HeadOfCommercialServices">Head of Commercial Services</option>
                      <option value="CommercialServicesOfficer">Commercial Services Officer (Max 3)</option>
                      <option value="DepartmentHead">Department Head</option>
                      <option value="DepartmentalRepresentative">Departmental Representative (Max 2)</option>
                      <option value="GroupDirector">Group Director</option>
                      <option value="SystemAdministrator">System Administrator</option>
                    </select>
                  </div>

                  {['DepartmentHead', 'DepartmentalRepresentative'].includes(selectedRole) && (
                    <div style={{ display: 'flex', flexDirection: 'column', gap: 6 }}>
                      <label style={{ fontSize: 12, fontWeight: 600 }}>Assigned Department</label>
                      <select
                        value={selectedDeptId}
                        onChange={e => setSelectedDeptId(e.target.value)}
                        style={{ padding: '8px 10px', borderRadius: 6, border: '1px solid #EDEBE9', fontSize: 13 }}
                      >
                        <option value="1">Applications</option>
                        <option value="2">Infrastructure & Cloud</option>
                        <option value="3">Information Security</option>
                        <option value="4">Data & Analytics</option>
                        <option value="5">Digital Channels</option>
                      </select>
                    </div>
                  )}

                  {errorMsg && (
                    <div style={{ color: '#D83B01', fontSize: 12, padding: 8, backgroundColor: '#FDE7E9', borderRadius: 6 }}>
                      {errorMsg}
                    </div>
                  )}
                </DialogContent>
                <DialogActions>
                  <Button appearance="subtle" onClick={() => setIsAssignDialogOpen(false)}>Cancel</Button>
                  <Button appearance="primary" disabled={!selectedUser} onClick={handleAssignRole}>
                    Confirm Role Assignment
                  </Button>
                </DialogActions>
              </DialogBody>
            </DialogSurface>
          </Dialog>
        }
      />

      {/* Admin Governance Note */}
      <div style={{ backgroundColor: '#FFFFFF', border: '1px solid #EDEBE9', borderRadius: 10, padding: '16px 20px', display: 'flex', gap: 14, alignItems: 'center' }}>
        <ShieldCheckmark24Regular style={{ color: '#742774', fontSize: 32 }} />
        <div>
          <div style={{ fontWeight: 600, color: '#242424', fontSize: 14 }}>Separation of Duties & System Administration Policy</div>
          <div style={{ color: '#616161', fontSize: 13, marginTop: 2 }}>
            System Administrators govern identity mapping, Azure AD synchronization, and platform health. In accordance with enterprise governance, administrative rights do NOT confer business approval or departmental sign-off privileges.
          </div>
        </div>
      </div>

      {/* User Directory & Role Assignments Table */}
      <Card style={{ backgroundColor: '#FFFFFF', padding: 20, borderRadius: 12, border: '1px solid #EDEBE9' }}>
        <Subtitle1 style={{ color: '#242424', fontWeight: 600, marginBottom: 16 }}>
          Registered Platform Users ({users.length})
        </Subtitle1>

        {loadingUsers ? (
          <Spinner size="medium" label="Loading directory..." />
        ) : (
          <div style={{ overflowX: 'auto' }}>
            <table style={{ width: '100%', borderCollapse: 'collapse', textAlign: 'left', fontSize: 13 }}>
              <thead>
                <tr style={{ borderBottom: '2px solid #EDEBE9', color: '#616161' }}>
                  <th style={{ padding: '10px 12px' }}>Name & Job Title</th>
                  <th style={{ padding: '10px 12px' }}>Corporate Email</th>
                  <th style={{ padding: '10px 12px' }}>Assigned Role</th>
                  <th style={{ padding: '10px 12px' }}>Department Scope</th>
                  <th style={{ padding: '10px 12px' }}>Status</th>
                </tr>
              </thead>
              <tbody>
                {users.map(u => {
                  const primaryRole = u.activeRoles[0]?.role ?? 'Unassigned'
                  const deptName = u.activeRoles.find(r => r.departmentName)?.departmentName
                  return (
                  <tr key={u.id} style={{ borderBottom: '1px solid #EDEBE9' }}>
                    <td style={{ padding: '12px' }}>
                      <div style={{ fontWeight: 600, color: '#242424' }}>{u.displayName}</div>
                      <div style={{ fontSize: 11, color: '#616161' }}>{u.jobTitle}</div>
                    </td>
                    <td style={{ padding: '12px', color: '#616161' }}>{u.email}</td>
                    <td style={{ padding: '12px' }}>
                      <Badge
                        appearance="tint"
                        style={{
                          backgroundColor: primaryRole === 'HeadOfCommercialServices' ? '#F4EBF7' : '#FAF9F8',
                          color: primaryRole === 'HeadOfCommercialServices' ? '#742774' : '#242424'
                        }}
                      >
                        {primaryRole}
                      </Badge>
                    </td>
                    <td style={{ padding: '12px', color: '#424242' }}>
                      {deptName ?? 'Enterprise (All Departments)'}
                    </td>
                    <td style={{ padding: '12px' }}>
                      <Badge appearance="tint" color={u.isActive ? 'success' : 'danger'}>
                        {u.isActive ? 'Active' : 'Inactive'}
                      </Badge>
                    </td>
                  </tr>
                  )
                })}
              </tbody>
            </table>
          </div>
        )}
      </Card>
    </div>
  )
}
