import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { departmentService, CreateProposalDto } from '@/services/departmentService'

export function useDepartments() {
  return useQuery({ queryKey: ['departments'], queryFn: departmentService.getDepartments })
}

export function useDepartmentSubmission(cycleId: string, deptId: string) {
  return useQuery({
    queryKey: ['departments', cycleId, deptId, 'submission'],
    queryFn: () => departmentService.getSubmission(cycleId, deptId),
    enabled: !!cycleId && !!deptId,
  })
}

export function useCreateProposal(cycleId: string, deptId: string) {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: (dto: CreateProposalDto) => departmentService.createProposal(dto),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['departments', cycleId, deptId, 'submission'] }),
  })
}

export function useSubmitDepartment() {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: ({ cycleId, deptId }: { cycleId: string; deptId: string }) =>
      departmentService.submitDepartment(cycleId, deptId),
    onSuccess: (_data, { cycleId, deptId }) =>
      qc.invalidateQueries({ queryKey: ['departments', cycleId, deptId, 'submission'] }),
  })
}
