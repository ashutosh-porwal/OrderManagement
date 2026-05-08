import { useEffect, useState } from 'react'
import toast from 'react-hot-toast'
import { orderApi } from '@/api/orderApi'
import type { Order, OrderStatus } from '@/types'
import { Button } from '@/components/ui/button'
import AdminNav from '@/components/AdminNav'

const ALL_STATUSES: OrderStatus[] = ['Pending', 'Confirmed', 'Shipped', 'Delivered', 'Cancelled']

const statusStyle: Record<OrderStatus, string> = {
  Pending: 'bg-yellow-100 text-yellow-700 dark:bg-yellow-900/30 dark:text-yellow-400',
  Confirmed: 'bg-blue-100 text-blue-700 dark:bg-blue-900/30 dark:text-blue-400',
  Shipped: 'bg-purple-100 text-purple-700 dark:bg-purple-900/30 dark:text-purple-400',
  Delivered: 'bg-green-100 text-green-700 dark:bg-green-900/30 dark:text-green-400',
  Cancelled: 'bg-muted text-muted-foreground',
}

export default function AdminOrdersPage() {
  const [orders, setOrders] = useState<Order[]>([])
  const [loading, setLoading] = useState(true)
  const [pendingStatus, setPendingStatus] = useState<Record<string, OrderStatus>>({})
  const [updatingId, setUpdatingId] = useState<string | null>(null)

  useEffect(() => {
    orderApi
      .getAll()
      .then((data) => {
        setOrders(data)
        const map: Record<string, OrderStatus> = {}
        data.forEach((o) => {
          map[o.id] = o.status
        })
        setPendingStatus(map)
      })
      .catch(() => toast.error('Failed to load orders'))
      .finally(() => setLoading(false))
  }, [])

  const handleUpdateStatus = async (orderId: string) => {
    const newStatus = pendingStatus[orderId]
    if (!newStatus) return
    setUpdatingId(orderId)
    try {
      const updated = await orderApi.updateStatus(orderId, { status: newStatus })
      setOrders((prev) => prev.map((o) => (o.id === updated.id ? updated : o)))
      setPendingStatus((prev) => ({ ...prev, [orderId]: updated.status }))
      toast.success('Status updated')
    } catch {
      toast.error('Failed to update status')
    } finally {
      setUpdatingId(null)
    }
  }

  if (loading) {
    return (
      <div>
        <AdminNav />
        <div className="space-y-2">
          {Array.from({ length: 5 }).map((_, i) => (
            <div key={i} className="h-12 rounded bg-muted animate-pulse" />
          ))}
        </div>
      </div>
    )
  }

  return (
    <div>
      <AdminNav />

      <h2 className="text-xl font-semibold mb-4">Orders ({orders.length})</h2>

      {orders.length === 0 ? (
        <p className="text-center py-16 text-muted-foreground">No orders yet.</p>
      ) : (
        <div className="border rounded-lg overflow-hidden">
          <table className="w-full text-sm">
            <thead className="bg-muted/50">
              <tr>
                <th className="text-left px-4 py-3 font-medium">Order</th>
                <th className="text-left px-4 py-3 font-medium hidden sm:table-cell">Date</th>
                <th className="text-right px-4 py-3 font-medium hidden md:table-cell">Items</th>
                <th className="text-right px-4 py-3 font-medium">Total</th>
                <th className="text-left px-4 py-3 font-medium">Status</th>
                <th className="px-4 py-3" />
              </tr>
            </thead>
            <tbody>
              {orders.map((order) => {
                const selectedStatus = pendingStatus[order.id] ?? order.status
                const isDirty = selectedStatus !== order.status
                const isUpdating = updatingId === order.id

                return (
                  <tr key={order.id} className="border-t">
                    <td className="px-4 py-3">
                      <span className="font-mono text-xs text-muted-foreground">
                        #{order.id.slice(0, 8).toUpperCase()}
                      </span>
                    </td>
                    <td className="px-4 py-3 text-muted-foreground hidden sm:table-cell">
                      {new Date(order.createdAt).toLocaleDateString()}
                    </td>
                    <td className="px-4 py-3 text-right text-muted-foreground hidden md:table-cell">
                      {order.items.length}
                    </td>
                    <td className="px-4 py-3 text-right font-medium">
                      ${order.totalAmount.toFixed(2)}
                    </td>
                    <td className="px-4 py-3">
                      <select
                        className="text-xs border rounded px-2 py-1 bg-background focus:outline-none focus:ring-1 focus:ring-ring"
                        value={selectedStatus}
                        onChange={(e) =>
                          setPendingStatus((prev) => ({
                            ...prev,
                            [order.id]: e.target.value as OrderStatus,
                          }))
                        }
                      >
                        {ALL_STATUSES.map((s) => (
                          <option key={s} value={s}>
                            {s}
                          </option>
                        ))}
                      </select>
                    </td>
                    <td className="px-4 py-3 text-right">
                      {isDirty && (
                        <Button
                          size="sm"
                          disabled={isUpdating}
                          onClick={() => handleUpdateStatus(order.id)}
                        >
                          {isUpdating ? 'Saving…' : 'Save'}
                        </Button>
                      )}
                      {!isDirty && (
                        <span
                          className={`text-xs px-2 py-1 rounded-full ${statusStyle[order.status]}`}
                        >
                          {order.status}
                        </span>
                      )}
                    </td>
                  </tr>
                )
              })}
            </tbody>
          </table>
        </div>
      )}
    </div>
  )
}
