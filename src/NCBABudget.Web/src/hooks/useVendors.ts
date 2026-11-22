import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { vendorService, CreateVendorDto } from '@/services/vendorService'

const VENDORS_KEY = ['vendors']

export function useVendors() {
  return useQuery({ queryKey: VENDORS_KEY, queryFn: vendorService.getVendors })
}

export function useVendorServices(vendorId: string) {
  return useQuery({
    queryKey: [...VENDORS_KEY, vendorId, 'services'],
    queryFn: () => vendorService.getVendorServices(vendorId),
    enabled: !!vendorId,
  })
}

export function useCreateVendor() {
  const qc = useQueryClient()
  return useMutation({
    mutationFn: (dto: CreateVendorDto) => vendorService.createVendor(dto),
    onSuccess: () => qc.invalidateQueries({ queryKey: VENDORS_KEY }),
  })
}

export function useRollForward() {
  return useMutation({ mutationFn: (cycleId: string) => vendorService.rollForward(cycleId) })
}
