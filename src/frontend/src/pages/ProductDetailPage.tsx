import { useEffect, useState } from 'react'
import { useParams, useNavigate, Link } from 'react-router-dom'
import { productApi } from '@/api/productApi'
import type { Product } from '@/types'
import { Button } from '@/components/ui/button'
import { Card, CardContent } from '@/components/ui/card'

export default function ProductDetailPage() {
  const { id } = useParams<{ id: string }>()
  const navigate = useNavigate()
  const [product, setProduct] = useState<Product | null>(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    if (!id) return
    productApi
      .getById(id)
      .then(setProduct)
      .catch(() => setError('Product not found'))
      .finally(() => setLoading(false))
  }, [id])

  if (loading) {
    return <div className="h-64 rounded-lg bg-muted animate-pulse max-w-2xl" />
  }

  if (error || !product) {
    return (
      <div className="text-center py-16 text-muted-foreground">
        <p>{error ?? 'Product not found'}</p>
        <Button variant="outline" className="mt-4" onClick={() => navigate('/products')}>
          Back to Products
        </Button>
      </div>
    )
  }

  const outOfStock = product.stockQuantity === 0
  const lowStock = product.stockQuantity > 0 && product.stockQuantity < 10

  return (
    <div className="max-w-2xl">
      <Link
        to="/products"
        className="text-sm text-muted-foreground hover:text-foreground transition-colors mb-6 inline-block"
      >
        ← Back to Products
      </Link>

      <Card>
        <CardContent className="pt-6 space-y-5">
          <div>
            <h1 className="text-2xl font-bold">{product.name}</h1>
            <p className="text-xs text-muted-foreground mt-1">
              Added {new Date(product.createdAt).toLocaleDateString()}
            </p>
          </div>

          <p className="text-muted-foreground">{product.description}</p>

          <div className="flex items-center justify-between pt-4 border-t">
            <span className="text-3xl font-bold">${product.price.toFixed(2)}</span>
            <span
              className={`text-sm font-medium ${
                outOfStock
                  ? 'text-destructive'
                  : lowStock
                  ? 'text-yellow-600 dark:text-yellow-400'
                  : 'text-green-600 dark:text-green-400'
              }`}
            >
              {outOfStock
                ? 'Out of Stock'
                : lowStock
                ? `Low Stock — ${product.stockQuantity} left`
                : `In Stock (${product.stockQuantity})`}
            </span>
          </div>

          <Link to={`/orders/new?productId=${product.id}`} className="block">
            <Button className="w-full" disabled={outOfStock}>
              {outOfStock ? 'Out of Stock' : 'Place Order'}
            </Button>
          </Link>
        </CardContent>
      </Card>
    </div>
  )
}
