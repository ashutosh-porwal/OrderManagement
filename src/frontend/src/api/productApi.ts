import api from './axiosInstance'
import type { Product, CreateProductRequest, AdjustInventoryRequest } from '@/types'

export const productApi = {
  getAll: () =>
    api.get<Product[]>('/api/products').then((r) => r.data),

  getById: (id: string) =>
    api.get<Product>(`/api/products/${id}`).then((r) => r.data),

  create: (data: CreateProductRequest) =>
    api.post<Product>('/api/products', data).then((r) => r.data),

  adjustInventory: (id: string, data: AdjustInventoryRequest) =>
    api.patch<Product>(`/api/products/${id}/inventory`, data).then((r) => r.data),
}
