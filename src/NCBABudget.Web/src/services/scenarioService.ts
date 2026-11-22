import apiClient from './apiClient'

export interface ChallengeScenario {
  id: string
  cycleId: string
  targetAmount: number
  allocationMethod: string
  status: string
  createdBy: string
  createdAt: string
  lines: ScenarioLine[]
}

export interface ScenarioLine {
  id: string
  scenarioId: string
  departmentId: string
  departmentName: string
  currentBudgetKes: number
  suggestedCutKes: number
  suggestedCutPct: number
  rationale: string
  isProtected: boolean
  appealStatus: string | null
}

export interface CreateScenarioDto {
  cycleId: string
  targetAmount: number
  allocationMethod: 'ProRata' | 'MetricWeighted' | 'Manual'
  metricWeights?: Record<string, number>
}

export const scenarioService = {
  getScenarios: (cycleId: string) =>
    apiClient.get<ChallengeScenario[]>(`/cycles/${cycleId}/scenarios`).then(r => r.data),
  getScenario: (id: string) => apiClient.get<ChallengeScenario>(`/scenarios/${id}`).then(r => r.data),
  createScenario: (dto: CreateScenarioDto) => apiClient.post<ChallengeScenario>('/scenarios', dto).then(r => r.data),
  publishScenario: (id: string) => apiClient.post<ChallengeScenario>(`/scenarios/${id}/publish`).then(r => r.data),
  raiseAppeal: (scenarioId: string, deptId: string, reason: string, evidence: string) =>
    apiClient.post(`/scenarios/${scenarioId}/departments/${deptId}/appeal`, { reason, evidence }).then(r => r.data),
  resolveAppeal: (appealId: string, decision: 'Approved' | 'Rejected', notes: string) =>
    apiClient.post(`/appeals/${appealId}/resolve`, { decision, notes }).then(r => r.data),
}
