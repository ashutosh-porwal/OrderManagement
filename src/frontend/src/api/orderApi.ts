import api from './axiosInstance'
import type { Order, PlaceOrderRequest, UpdateOrderStatusRequest } from '@/types'

export const orderApi = {
  getAll: () =>
    api.get<Order[]>('/api/orders').then((r) => r.data),

  placeOrder: (data: PlaceOrderRequest) =>
    api.post<Order>('/api/orders', data).then((r) => r.data),

  getById: (id: string) =>
    api.get<Order>(`/api/orders/${id}`).then((r) => r.data),

  getByUser: (userId: string) =>
    api.get<Order[]>(`/api/orders/user/${userId}`).then((r) => r.data),

  cancel: (id: string) =>
    api.patch<Order>(`/api/orders/${id}/cancel`).then((r) => r.data),

  updateStatus: (id: string, data: UpdateOrderStatusRequest) =>
    api.patch<Order>(`/api/orders/${id}/status`, data).then((r) => r.data),
}
