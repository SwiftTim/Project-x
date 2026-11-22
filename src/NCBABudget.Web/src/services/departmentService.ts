import apiClient from './apiClient'

export interface Department {
  id: string
  name: string
  code: string
  headUserId: string
}

export interface DepartmentSubmission {
  id: string
  cycleId: string
  departmentId: string
  departmentName: string
  status: string
  submittedBy: string | null
  submittedAt: string | null
  attestedAt: string | null
  proposals: Proposal[]
}

export interface Proposal {
  id: string
  submissionId: string
  serviceName: string
  suggestedVendor: string
  costEstimate: number
  currency: string
  rationale: string
  benefits: string
  roiEstimate: string
  architecturePlacement: string
  riskOfNotProceeding: string
  priority: 'Must' | 'Should' | 'Could'
  status: string
  createdBy: string
}

export interface CreateProposalDto {
  submissionId: string
  serviceName: string
  suggestedVendor: string
  costEstimate: number
  currency: string
  rationale: string
  benefits: string
  roiEstimate: string
  architecturePlacement: string
  riskOfNotProceeding: string
  priority: 'Must' | 'Should' | 'Could'
}

export const departmentService = {
  getDepartments: () => apiClient.get<Department[]>('/departments').then(r => r.data),
  getSubmission: (cycleId: string, deptId: string) =>
    apiClient.get<DepartmentSubmission>(`/cycles/${cycleId}/departments/${deptId}/submission`).then(r => r.data),
  createProposal: (dto: CreateProposalDto) => apiClient.post<Proposal>('/proposals', dto).then(r => r.data),
  updateProposal: (id: string, dto: Partial<CreateProposalDto>) =>
    apiClient.put<Proposal>(`/proposals/${id}`, dto).then(r => r.data),
  submitDepartment: (cycleId: string, deptId: string) =>
    apiClient.post(`/cycles/${cycleId}/departments/${deptId}/submit`).then(r => r.data),
  attestDepartment: (cycleId: string, deptId: string) =>
    apiClient.post(`/cycles/${cycleId}/departments/${deptId}/attest`).then(r => r.data),
}
