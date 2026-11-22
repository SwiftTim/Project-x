import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { cycleService, CreateCycleDto } from '@/services/cycleService'

export const CYCLES_KEY = ['cycles']

export function useCycles() {
  return useQuery({ queryKey: CYCLES_KEY, queryFn: cycleService.getCycles })
}

export function useCycle(id: string) {
  return useQuery({ queryKey: [...CYCLES_KEY, id], queryFn: () => cycleService.getCycle(id), enabled: !!id })
}

export function useCycleDashboard(id: string) {
  return useQuery({
    queryKey: [...CYCLES_KEY, id, 'dashboard'],
    queryFn: () => cycleService.getCycleDashboard(id),
    enabled: !!id,
  })
}

export function useCreateCycle() {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: (dto: CreateCycleDto) => cycleService.createCycle(dto),
    onSuccess: () => qc.invalidateQueries({ queryKey: CYCLES_KEY }),
  })
}

export function usePublishCycle() {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: (id: string) => cycleService.publishCycle(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: CYCLES_KEY }),
  })
}

export function useAdvanceStage() {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: (id: string) => cycleService.advanceStage(id),
    onSuccess: (_data, id) => qc.invalidateQueries({ queryKey: [...CYCLES_KEY, id] }),
  })
}
