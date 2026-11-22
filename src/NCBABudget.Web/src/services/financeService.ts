import apiClient from './apiClient'

export interface WorkbenchSummary {
  cycleId: string
  vendorMismatchCount: number
  taxReviewCount: number
  fxUnconfirmedCount: number
  actualsReviewCount: number
  totalPendingKes: number
  certificateIssued: boolean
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
