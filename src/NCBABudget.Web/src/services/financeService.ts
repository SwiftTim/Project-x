import apiClient from './apiClient'

export interface WorkbenchSummary {
  cycleId: string
  // Summary counters (used by FinanceWorkbenchPage)
  totalLinesInScope: number
  totalValidated: number
  totalPending: number
  totalQueried: number
  totalPendingKes: number
  vendorMismatchCount: number
  taxReviewCount: number
  fxUnconfirmedCount: number
  actualsReviewCount: number
  certificateIssued: boolean
  // Line-level arrays (used by FinanceWorkbenchPage tabs)
  pendingValidation: Array<{
    costLineId: number
    serviceName: string
    vendorName: string
    departmentName: string
    baseCost: number
    currency: string
    costInKes: number
    taxTreatmentCode: string
    financeStatus: string
    evidenceUrl: string | null
    hasOpenTaxQuery: boolean
  }>
  taxReviews: Array<Record<string, unknown>>
  vendorMismatches: Array<Record<string, unknown>>
  fxUnconfirmed: never[]
}

export interface WorkbenchLine {
  id: string
  costLineId: string
  vendorName: string
  serviceName: string
  issue: string
  currency: string
  amount: number
  amountKes: number
  status: string
  notes: string | null
}

export const financeService = {
  getWorkbench: (cycleId: string) => apiClient.get<WorkbenchSummary>(`/cycles/${cycleId}/finance/workbench`).then(r => r.data),
  getVendorMismatches: (cycleId: string) => apiClient.get<WorkbenchLine[]>(`/cycles/${cycleId}/finance/vendor-mismatches`).then(r => r.data),
  getTaxReview: (cycleId: string) => apiClient.get<WorkbenchLine[]>(`/cycles/${cycleId}/finance/tax-review`).then(r => r.data),
  getFxUnconfirmed: (cycleId: string) => apiClient.get<WorkbenchLine[]>(`/cycles/${cycleId}/finance/fx-unconfirmed`).then(r => r.data),
  getActualsReview: (cycleId: string) => apiClient.get<WorkbenchLine[]>(`/cycles/${cycleId}/finance/actuals-review`).then(r => r.data),
  validateLine: (cycleId: string, lineId: string, notes?: string) =>
    apiClient.post(`/cycles/${cycleId}/finance/validate/${lineId}`, { notes }).then(r => r.data),
  queryLine: (cycleId: string, lineId: string, notes: string) =>
    apiClient.post(`/cycles/${cycleId}/finance/query/${lineId}`, { notes }).then(r => r.data),
  rejectLine: (cycleId: string, lineId: string, notes: string) =>
    apiClient.post(`/cycles/${cycleId}/finance/reject/${lineId}`, { notes }).then(r => r.data),
  bulkValidate: (cycleId: string, ids: string[]) =>
    apiClient.post(`/cycles/${cycleId}/finance/bulk-validate`, { ids }).then(r => r.data),
  issueCertificate: (cycleId: string) =>
    apiClient.post(`/cycles/${cycleId}/finance/issue-certificate`).then(r => r.data),
}
