import apiClient from './apiClient'

export interface BudgetCycle {
  id: string
  name: string
  year: number
  status: string
  startDate: string
  endDate: string
  baselineYear: number
  defaultCpiPct: number
  currentStage: number
  createdBy: string
  createdAt: string
}

export interface CycleDashboard {
  cycleId: string
  // Finance summary fields (used by DashboardPage)
  totalKes: number
  totalLines: number
  validatedLines: number
  pendingValidationLines: number
  // Breakdown arrays
  byDepartment: Array<{ departmentName: string; totalKes: number }>
  byCurrency: Array<{ currency: string; totalKes: number }>
  byVendor: Array<{ vendorName: string; totalKes: number }>
  growthDrivers: Array<{ serviceName: string; growth: number; totalKes: number }>
  // Legacy / alternate field names
  totalOpexKes?: number
  vendorCount?: number
  departmentCount?: number
  stageProgress?: number
  stages?: Array<{ stageNumber: number; name: string; status: string; openDate: string; closeDate: string }>
  spendByDepartment?: Array<{ department: string; totalKes: number }>
  spendByCurrency?: Array<{ currency: string; totalKes: number }>
  topVendors?: Array<{ vendorName: string; totalKes: number }>
}

export interface CreateCycleDto {
  name: string
  year: number
  baselineYear: number
  defaultCpiPct: number
  startDate: string
  endDate: string
}

export const cycleService = {
  getCycles: () => apiClient.get<BudgetCycle[]>('/cycles').then(r => r.data),
  getCycle: (id: string) => apiClient.get<BudgetCycle>(`/cycles/${id}`).then(r => r.data),
  createCycle: (dto: CreateCycleDto) => apiClient.post<BudgetCycle>('/cycles', dto).then(r => r.data),
  publishCycle: (id: string) => apiClient.post<BudgetCycle>(`/cycles/${id}/publish`).then(r => r.data),
  getCycleDashboard: (id: string) => apiClient.get<CycleDashboard>(`/cycles/${id}/dashboard`).then(r => r.data),
  advanceStage: (id: string) => apiClient.post<BudgetCycle>(`/cycles/${id}/advance-stage`).then(r => r.data),
  takeSnapshot: (id: string) => apiClient.post(`/cycles/${id}/snapshot`).then(r => r.data),
  getSnapshots: (id: string) => apiClient.get(`/cycles/${id}/snapshots`).then(r => r.data),
}
