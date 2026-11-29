import apiClient from './apiClient'

export interface UserProfileDto {
  id: number
  entraObjectId: string
  displayName: string
  email: string
  jobTitle: string
  role: string
  roleLabel: string
  departmentId?: number
  departmentName?: string
  isActive: boolean
  lastLoginAt?: string
}

export interface DirectoryUserDto {
  entraObjectId: string
  displayName: string
  email: string
  jobTitle?: string
}

export interface RoleAssignmentDto {
  id: number
  userId: number
  displayName: string
  email: string
  role: string
  departmentId?: number
  assignedAt: string
  assignedByName: string
}

export interface AssignRoleRequestDto {
  entraObjectId: string
  displayName: string
  email: string
  jobTitle?: string
  role: string
  departmentId?: number
}

export const identityService = {
  getMyProfile: () => apiClient.get<UserProfileDto>('/identity/me').then(r => r.data),
  searchUsers: (query: string) => apiClient.get<DirectoryUserDto[]>(`/identity/users/search?q=${encodeURIComponent(query)}`).then(r => r.data),
  getAllUsers: () => apiClient.get<UserProfileDto[]>('/identity/users').then(r => r.data),
  getCSofficers: () => apiClient.get<RoleAssignmentDto[]>('/identity/commercial-services').then(r => r.data),
  assignCSofficer: (dto: AssignRoleRequestDto) => apiClient.post<RoleAssignmentDto>('/identity/commercial-services/assign', dto).then(r => r.data),
  revokeCSofficer: (assignmentId: number) => apiClient.delete(`/identity/commercial-services/${assignmentId}`).then(r => r.data),
  getDeptRepresentatives: (deptId: number) => apiClient.get<RoleAssignmentDto[]>(`/identity/departments/${deptId}/representatives`).then(r => r.data),
  assignDeptRepresentative: (deptId: number, dto: AssignRoleRequestDto) => apiClient.post<RoleAssignmentDto>(`/identity/departments/${deptId}/representatives`, dto).then(r => r.data),
  revokeDeptRepresentative: (deptId: number, assignmentId: number) => apiClient.delete(`/identity/departments/${deptId}/representatives/${assignmentId}`).then(r => r.data),
  adminAssignRole: (dto: AssignRoleRequestDto) => apiClient.post<RoleAssignmentDto>('/identity/admin/roles', dto).then(r => r.data),
  adminRevokeRole: (assignmentId: number) => apiClient.delete(`/identity/admin/roles/${assignmentId}`).then(r => r.data),
}
