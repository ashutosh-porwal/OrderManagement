// ── Auth ─────────────────────────────────────────────────────────────────────

export type UserRole = 'User' | 'Admin'

export interface AuthUser {
  id: string
  email: string
  role: UserRole
}

export interface LoginRequest {
  email: string
  password: string
}

export interface RegisterRequest {
  firstName: string
  lastName: string
  email: string
  password: string
}

export interface AuthResponse {
  token: string
  userId: string
  email: string
  role: UserRole
}

// ── Product ───────────────────────────────────────────────────────────────────

export interface Product {
  id: string
  name: string
  description: string
  price: number
  stockQuantity: number
  createdAt: string
}

export interface CreateProductRequest {
  name: string
  description: string
  price: number
  stockQuantity: number
}

export interface AdjustInventoryRequest {
  quantityChange: number
  reason: string
}

// ── Order ─────────────────────────────────────────────────────────────────────

export type OrderStatus = 'Pending' | 'Confirmed' | 'Shipped' | 'Delivered' | 'Cancelled'

export interface OrderItem {
  id: string
  productId: string
  productName: string
  unitPrice: number
  quantity: number
  subtotal: number
}

export interface Order {
  id: string
  userId: string
  status: OrderStatus
  totalAmount: number
  createdAt: string
  items: OrderItem[]
}

export interface PlaceOrderItemRequest {
  productId: string
  quantity: number
}

export interface PlaceOrderRequest {
  items: PlaceOrderItemRequest[]
}

export interface UpdateOrderStatusRequest {
  status: OrderStatus
}

// ── API ───────────────────────────────────────────────────────────────────────

export interface ApiError {
  message: string
  errors?: Record<string, string[]>
}
