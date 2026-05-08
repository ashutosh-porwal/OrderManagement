import { useEffect, useState } from 'react'
import { useParams, useNavigate, Link } from 'react-router-dom'
import toast from 'react-hot-toast'
import { orderApi } from '@/api/orderApi'
import type { Order, OrderStatus } from '@/types'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'

const statusStyle: Record<OrderStatus, string> = {
  Pending: 'bg-yellow-100 text-yellow-700 dark:bg-yellow-900/30 dark:text-yellow-400',
  Confirmed: 'bg-blue-100 text-blue-700 dark:bg-blue-900/30 dark:text-blue-400',
  Shipped: 'bg-purple-100 text-purple-700 dark:bg-purple-900/30 dark:text-purple-400',
  Delivered: 'bg-green-100 text-green-700 dark:bg-green-900/30 dark:text-green-400',
  Cancelled: 'bg-muted text-muted-foreground',
}

export default function OrderDetailPage() {
  const { id } = useParams<{ id: string }>()
  const navigate = useNavigate()
  const [order, setOrder] = useState<Order | null>(null)
  const [loading, setLoading] = useState(true)
  const [cancelling, setCancelling] = useState(false)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    if (!id) return
    orderApi
      .getById(id)
      .then(setOrder)
      .catch(() => setError('Order not found'))
      .finally(() => setLoading(false))
  }, [id])

  const handleCancel = async () => {
    if (!order) return
    setCancelling(true)
    try {
      const updated = await orderApi.cancel(order.id)
      setOrder(updated)
      toast.success('Order cancelled')
    } catch {
      toast.error('Failed to cancel order')
    } finally {
      setCancelling(false)
    }
  }

  if (loading) {
    return <div className="h-64 rounded-lg bg-muted animate-pulse max-w-2xl" />
  }

  if (error || !order) {
    return (
      <div className="text-center py-16 text-muted-foreground">
        <p>{error ?? 'Order not found'}</p>
        <Button variant="outline" className="mt-4" onClick={() => navigate('/orders')}>
          Back to Orders
        </Button>
      </div>
    )
  }

  return (
    <div className="max-w-2xl space-y-6">
      <Link
        to="/orders"
        className="text-sm text-muted-foreground hover:text-foreground transition-colors inline-block"
      >
        ← Back to Orders
      </Link>

      <Card>
        <CardHeader className="pb-3">
          <div className="flex items-start justify-between">
            <div>
              <CardTitle className="text-base font-mono">
                #{order.id.slice(0, 8).toUpperCase()}
              </CardTitle>
              <p className="text-xs text-muted-foreground mt-1">
                Placed {new Date(order.createdAt).toLocaleDateString()}
              </p>
            </div>
            <span className={`text-xs px-2 py-1 rounded-full ${statusStyle[order.status]}`}>
              {order.status}
            </span>
          </div>
        </CardHeader>

        <CardContent className="space-y-4">
          <table className="w-full text-sm">
            <thead>
              <tr className="border-b">
                <th className="text-left pb-2 font-medium text-muted-foreground">Product</th>
                <th className="text-right pb-2 font-medium text-muted-foreground">Qty</th>
                <th className="text-right pb-2 font-medium text-muted-foreground">Unit</th>
                <th className="text-right pb-2 font-medium text-muted-foreground">Subtotal</th>
              </tr>
            </thead>
            <tbody>
              {order.items.map((item) => (
                <tr key={item.id} className="border-b last:border-0">
                  <td className="py-2">{item.productName}</td>
                  <td className="py-2 text-right">{item.quantity}</td>
                  <td className="py-2 text-right">${item.unitPrice.toFixed(2)}</td>
                  <td className="py-2 text-right font-medium">${item.subtotal.toFixed(2)}</td>
                </tr>
              ))}
            </tbody>
          </table>

          <div className="flex items-center justify-between pt-2 border-t">
            <span className="font-semibold">Total</span>
            <span className="text-lg font-bold">${order.totalAmount.toFixed(2)}</span>
          </div>

          {order.status === 'Pending' && (
            <Button
              variant="outline"
              className="w-full text-destructive hover:bg-destructive/10 hover:text-destructive border-destructive/50"
              onClick={handleCancel}
              disabled={cancelling}
            >
              {cancelling ? 'Cancelling…' : 'Cancel Order'}
            </Button>
          )}
        </CardContent>
      </Card>
    </div>
  )
}
