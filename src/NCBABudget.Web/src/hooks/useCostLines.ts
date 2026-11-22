import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { costLineService, CostLineFilters, UpdateCostLineDto } from '@/services/costLineService'

export function useCostLines(cycleId: string, filters?: CostLineFilters) {
  return useQuery({
    queryKey: ['costlines', cycleId, filters],
    queryFn: () => costLineService.getCostLines(cycleId, filters),
    enabled: !!cycleId,
  })
}

export function useUpdateCostLine(cycleId: string) {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: ({ id, dto }: { id: string; dto: UpdateCostLineDto }) => costLineService.updateCostLine(id, dto),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['costlines', cycleId] }),
  })
}

export function useAttachEvidence(cycleId: string) {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: ({ id, url }: { id: string; url: string }) => costLineService.attachEvidence(id, url),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['costlines', cycleId] }),
  })
}
