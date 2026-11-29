import apiClient from './apiClient'

export interface EntryProgressDto {
  cycleId: number
  cycleName: string
  totalLines: number
  confirmedLines: number
  unconfirmedLines: number
  openProposals: number
  totalVendors: number
  confirmedVendors: number
}

export interface VendorQueueDto {
  vendorId: number
  vendorName: string
  country: string
  status: string
  totalLines: number
  confirmedLines: number
  totalKes: number
}

export interface CostLineEntryDto {
  id: number
  vendorServiceId: number
  vendorName: string
  serviceName: string
  departmentName: string
  pricingBasis: string
  cpiPct?: number
  priorYearBaseNative?: number
  computedBaseNative: number
  baseCost: number
  isCustom: boolean
  isAddition: boolean
  isProtected: boolean
  currency: string
  fxRate: number
  taxTreatmentId?: number
  taxTreatmentCode?: string
  taxRate: number
  taxAmount: number
  totalCostInclTax: number
  costInKes: number
  entryStatus: string
  financeStatus: string
  evidenceUrl?: string
  lastAdjustmentJustification?: string
}

export interface VendorEntryDto {
  vendorId: number
  vendorName: string
  country: string
  lines: CostLineEntryDto[]
}

export interface ConfirmLineDto {
  customBaseNative?: number
  justification?: string
  evidenceUrl?: string
}

export interface ProposalEntryDto {
  id: number
  departmentId: number
  departmentName: string
  serviceName: string
  suggestedVendor?: string
  costEstimate: number
  currency: string
  rationale?: string
  benefits?: string
  roiEstimate?: string
  priority: string
  status: string
  createdBy: string
}

export interface ResolveProposalDto {
  decision: 'Merged' | 'NewService' | 'NewVendor' | 'Returned'
  targetVendorServiceId?: number
  targetVendorId?: number
  newVendorName?: string
  newVendorCountry?: string
  newServiceName?: string
  note?: string
  returnedReason?: string
}

export interface EntryCompletionCheckDto {
  cycleId: number
  isReadyToClose: boolean
  unconfirmedLinesCount: number
  unmatchedProposalsCount: number
  customLinesMissingJustificationCount: number
  blockingReasons: string[]
}

export const entryService = {
  getProgress: (cycleId: number | string) =>
    apiClient.get<EntryProgressDto>(`/cycles/${cycleId}/entry/progress`).then(r => r.data),

  getVendorQueue: (cycleId: number | string, search?: string) =>
    apiClient
      .get<VendorQueueDto[]>(`/cycles/${cycleId}/entry/vendors`, { params: search ? { search } : undefined })
      .then(r => r.data),

  getVendorLines: (cycleId: number | string, vendorId: number) =>
    apiClient.get<VendorEntryDto>(`/cycles/${cycleId}/entry/vendors/${vendorId}`).then(r => r.data),

  getOpenProposals: (cycleId: number | string) =>
    apiClient.get<ProposalEntryDto[]>(`/cycles/${cycleId}/entry/proposals`).then(r => r.data),

  confirmLine: (cycleId: number | string, lineId: number, dto: ConfirmLineDto) =>
    apiClient.put<CostLineEntryDto>(`/cycles/${cycleId}/entry/lines/${lineId}/confirm`, dto).then(r => r.data),

  resolveProposal: (cycleId: number | string, proposalId: number, dto: ResolveProposalDto) =>
    apiClient.post(`/cycles/${cycleId}/entry/proposals/${proposalId}/resolve`, dto).then(r => r.data),

  getCompletionCheck: (cycleId: number | string) =>
    apiClient.get<EntryCompletionCheckDto>(`/cycles/${cycleId}/entry/completion-check`).then(r => r.data),
}
