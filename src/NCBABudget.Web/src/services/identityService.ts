import apiClient from './apiClient'

export interface DepartmentAccessDto {
  departmentId: number
  departmentName: string
  departmentCode: string
  role: string
}

export interface UserProfileDto {
  userId: number
  email: string
  displayName: string
  jobTitle?: string
  roles: string[]
  departments: DepartmentAccessDto[]
  activeCycleId?: number
  activeCycleName?: string
  currentStageNumber?: number
  currentStageName?: string
  recommendedPortal: string
}

export interface RoleAssignmentDto {
  id: number
  userId: number
  userEmail: string
  userDisplayName: string
  role: string
  departmentId?: number
  departmentName?: string
  cycleId?: number
  isActive: boolean
  assignedBy: string
  assignedAt: string
  revokedBy?: string
  revokedAt?: string
  notes?: string
}

export interface DirectoryUserDto {
  id: number
  entraObjectId: string
  email: string
  displayName: string
  jobTitle?: string
  isActive: boolean
  activeRoles: RoleAssignmentDto[]
}

export interface AssignRoleRequestDto {
  userId: number
  role: string
  departmentId?: number
  cycleId?: number
  notes?: string
}

export const identityService = {
  getMyProfile: () => apiClient.get<UserProfileDto>('/identity/me').then(r => r.data),
  searchUsers: (query: string) => apiClient.get<DirectoryUserDto[]>(`/identity/users/search?q=${encodeURIComponent(query)}`).then(r => r.data),
  getAllUsers: () => apiClient.get<DirectoryUserDto[]>('/identity/users/search?q=').then(r => r.data),
  getCSofficers: () => apiClient.get<RoleAssignmentDto[]>('/identity/commercial-services').then(r => r.data),
  assignCSofficer: (dto: AssignRoleRequestDto) => apiClient.post<RoleAssignmentDto>('/identity/commercial-services/assign', dto).then(r => r.data),
  revokeCSofficer: (assignmentId: number) => apiClient.delete(`/identity/commercial-services/${assignmentId}`).then(r => r.data),
  getDeptRepresentatives: (deptId: number) => apiClient.get<RoleAssignmentDto[]>(`/identity/departments/${deptId}/representatives`).then(r => r.data),
  assignDeptRepresentative: (deptId: number, dto: AssignRoleRequestDto) => apiClient.post<RoleAssignmentDto>(`/identity/departments/${deptId}/representatives`, dto).then(r => r.data),
  revokeDeptRepresentative: (deptId: number, assignmentId: number) => apiClient.delete(`/identity/departments/${deptId}/representatives/${assignmentId}`).then(r => r.data),
  adminAssignRole: (dto: AssignRoleRequestDto) => apiClient.post<RoleAssignmentDto>('/identity/admin/roles', dto).then(r => r.data),
}
