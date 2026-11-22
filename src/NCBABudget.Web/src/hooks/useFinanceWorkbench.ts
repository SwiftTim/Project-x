import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { financeService } from '@/services/financeService'

export function useFinanceWorkbench(cycleId: string) {
  return useQuery({
    queryKey: ['finance', cycleId, 'workbench'],
    queryFn: () => financeService.getWorkbench(cycleId),
    enabled: !!cycleId,
  })
}

export function useVendorMismatches(cycleId: string) {
  return useQuery({
    queryKey: ['finance', cycleId, 'vendor-mismatches'],
    queryFn: () => financeService.getVendorMismatches(cycleId),
    enabled: !!cycleId,
  })
}

export function useTaxReview(cycleId: string) {
  return useQuery({
    queryKey: ['finance', cycleId, 'tax-review'],
    queryFn: () => financeService.getTaxReview(cycleId),
    enabled: !!cycleId,
  })
}

export function useFxUnconfirmed(cycleId: string) {
  return useQuery({
    queryKey: ['finance', cycleId, 'fx-unconfirmed'],
    queryFn: () => financeService.getFxUnconfirmed(cycleId),
    enabled: !!cycleId,
  })
}

export function useActualsReview(cycleId: string) {
  return useQuery({
    queryKey: ['finance', cycleId, 'actuals-review'],
    queryFn: () => financeService.getActualsReview(cycleId),
    enabled: !!cycleId,
  })
}

export function useValidateLine(cycleId: string) {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: ({ lineId, notes }: { lineId: string; notes?: string }) =>
      financeService.validateLine(cycleId, lineId, notes),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['finance', cycleId] }),
  })
}

export function useBulkValidate(cycleId: string) {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: (ids: string[]) => financeService.bulkValidate(cycleId, ids),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['finance', cycleId] }),
  })
}

export function useIssueCertificate(cycleId: string) {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: () => financeService.issueCertificate(cycleId),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['finance', cycleId] }),
  })
}
