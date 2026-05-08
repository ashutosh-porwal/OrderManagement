import { useEffect, useState } from 'react'
import { useSearchParams, useNavigate } from 'react-router-dom'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import toast from 'react-hot-toast'
import { productApi } from '@/api/productApi'
import { orderApi } from '@/api/orderApi'
import type { Product } from '@/types'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import {
  Card,
  CardContent,
  CardFooter,
  CardHeader,
  CardTitle,
} from '@/components/ui/card'

const schema = z.object({
  quantity: z.coerce
    .number({ invalid_type_error: 'Enter a number' })
    .int('Must be a whole number')
    .min(1, 'Quantity must be at least 1'),
})

type FormData = z.infer<typeof schema>

export default function PlaceOrderPage() {
  const [searchParams] = useSearchParams()
  const navigate = useNavigate()
  const productId = searchParams.get('productId')

  const [product, setProduct] = useState<Product | null>(null)
  const [loading, setLoading] = useState(true)
  const [fetchError, setFetchError] = useState<string | null>(null)

  const {
    register,
    handleSubmit,
    watch,
    formState: { errors, isSubmitting },
  } = useForm<FormData>({
    resolver: zodResolver(schema),
    defaultValues: { quantity: 1 },
  })

  const quantity = watch('quantity') || 0

  useEffect(() => {
    if (!productId) {
      navigate('/products')
      return
    }
    productApi
      .getById(productId)
      .then(setProduct)
      .catch(() => setFetchError('Product not found'))
      .finally(() => setLoading(false))
  }, [productId, navigate])

  const onSubmit = async (data: FormData) => {
    if (!product) return
    try {
      const order = await orderApi.placeOrder({
        items: [{ productId: product.id, quantity: data.quantity }],
      })
      toast.success('Order placed successfully!')
      navigate(`/orders/${order.id}`)
    } catch {
      toast.error('Failed to place order. Please try again.')
    }
  }

  if (loading) {
    return <div className="h-64 rounded-lg bg-muted animate-pulse max-w-md" />
  }

  if (fetchError || !product) {
    return (
      <div className="text-center py-16 text-muted-foreground">
        <p>{fetchError ?? 'Product not found'}</p>
        <Button variant="outline" className="mt-4" onClick={() => navigate('/products')}>
          Back to Products
        </Button>
      </div>
    )
  }

  const total = product.price * (Number(quantity) || 0)

  return (
    <div className="max-w-md">
      <h1 className="text-2xl font-bold mb-6">Place Order</h1>
      <Card>
        <CardHeader>
          <CardTitle className="text-base">{product.name}</CardTitle>
        </CardHeader>
        <form onSubmit={handleSubmit(onSubmit)}>
          <CardContent className="space-y-4">
            <div className="flex items-center justify-between text-sm">
              <span className="text-muted-foreground">Unit price</span>
              <span className="font-medium">${product.price.toFixed(2)}</span>
            </div>
            <div className="flex items-center justify-between text-sm">
              <span className="text-muted-foreground">Available stock</span>
              <span className="font-medium">{product.stockQuantity}</span>
            </div>
            <div className="space-y-1 pt-2 border-t">
              <Label htmlFor="quantity">Quantity</Label>
              <Input
                id="quantity"
                type="number"
                min={1}
                max={product.stockQuantity}
                {...register('quantity')}
              />
              {errors.quantity && (
                <p className="text-sm text-destructive">{errors.quantity.message}</p>
              )}
            </div>
            {total > 0 && (
              <div className="flex items-center justify-between pt-2 border-t text-sm font-semibold">
                <span>Order total</span>
                <span>${total.toFixed(2)}</span>
              </div>
            )}
          </CardContent>
          <CardFooter>
            <Button
              type="submit"
              className="w-full"
              disabled={isSubmitting || product.stockQuantity === 0}
            >
              {isSubmitting ? 'Placing order…' : 'Confirm Order'}
            </Button>
          </CardFooter>
        </form>
      </Card>
    </div>
  )
}
