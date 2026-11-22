import apiClient from './apiClient'

export interface Vendor {
  id: string
  vendorName: string
  sapVendorNumber: string
  country: string
  status: string
  createdAt: string
}

export interface VendorService {
  id: string
  vendorId: string
  serviceName: string
  shortDescription: string
  fullDescription: string
  architecturePlacement: string
  status: string
  ownerId: string
  departmentId: string
  renewalDate: string
}

export interface CreateVendorDto {
  vendorName: string
  sapVendorNumber: string
  country: string
}

export const vendorService = {
  getVendors: () => apiClient.get<Vendor[]>('/vendors').then(r => r.data),
  getVendor: (id: string) => apiClient.get<Vendor>(`/vendors/${id}`).then(r => r.data),
  createVendor: (dto: CreateVendorDto) => apiClient.post<Vendor>('/vendors', dto).then(r => r.data),
  updateVendor: (id: string, dto: Partial<CreateVendorDto>) => apiClient.put<Vendor>(`/vendors/${id}`, dto).then(r => r.data),
  getVendorServices: (vendorId: string) => apiClient.get<VendorService[]>(`/vendors/${vendorId}/services`).then(r => r.data),
  rollForward: (cycleId: string) => apiClient.post(`/vendors/roll-forward`, { cycleId }).then(r => r.data),
}
