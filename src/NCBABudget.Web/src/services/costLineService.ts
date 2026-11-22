import apiClient from './apiClient'

export interface CostLine {
  id: string
  cycleId: string
  vendorServiceId: string
  vendorName: string
  serviceName: string
  departmentName: string
  pricingBasis: 'CPI' | 'Fixed' | 'Contracted'
  cpiPct: number
  baseCost: number
  taxTreatmentId: string
  taxAmount: number
  totalCostInclTax: number
  currency: string
  fxRate: number
  costInKes: number
  financeStatus: string
  financeValidatedBy: string | null
  financeValidatedAt: string | null
  evidenceUrl: string | null
}

export interface CostLineFilters {
  departmentId?: string
  vendorId?: string
  financeStatus?: string
  currency?: string
}

export interface UpdateCostLineDto {
  pricingBasis?: 'CPI' | 'Fixed' | 'Contracted'
  cpiPct?: number
  baseCost?: number
  taxTreatmentId?: string
  currency?: string
  fxRate?: number
}

export const costLineService = {
  getCostLines: (cycleId: string, filters?: CostLineFilters) =>
    apiClient.get<CostLine[]>(`/cycles/${cycleId}/cost-lines`, { params: filters }).then(r => r.data),
  getCostLine: (id: string) => apiClient.get<CostLine>(`/cost-lines/${id}`).then(r => r.data),
  updateCostLine: (id: string, dto: UpdateCostLineDto) =>
    apiClient.put<CostLine>(`/cost-lines/${id}`, dto).then(r => r.data),
  attachEvidence: (id: string, evidenceUrl: string) =>
    apiClient.patch(`/cost-lines/${id}/evidence`, { evidenceUrl }).then(r => r.data),
  exportExcel: (cycleId: string, filters?: CostLineFilters) =>
    apiClient.get(`/cycles/${cycleId}/cost-lines/export`, { params: filters, responseType: 'blob' }).then(r => r.data),
}
