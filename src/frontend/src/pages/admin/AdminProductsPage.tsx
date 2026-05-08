import { Fragment, useEffect, useState } from 'react'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import toast from 'react-hot-toast'
import { productApi } from '@/api/productApi'
import type { Product } from '@/types'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import AdminNav from '@/components/AdminNav'

// ── Schemas ──────────────────────────────────────────────────────────────────

const createSchema = z.object({
  name: z.string().min(1, 'Required'),
  description: z.string().min(1, 'Required'),
  price: z.coerce
    .number({ invalid_type_error: 'Enter a number' })
    .positive('Must be greater than 0'),
  stockQuantity: z.coerce
    .number({ invalid_type_error: 'Enter a number' })
    .int()
    .min(0, 'Cannot be negative'),
})

const adjustSchema = z.object({
  quantityChange: z.coerce
    .number({ invalid_type_error: 'Enter a number' })
    .int('Must be a whole number')
    .refine((n) => n !== 0, 'Cannot be zero'),
  reason: z.string().min(1, 'Required'),
})

type CreateForm = z.infer<typeof createSchema>
type AdjustForm = z.infer<typeof adjustSchema>

// ── Sub-components ────────────────────────────────────────────────────────────

function CreateProductCard({ onCreated }: { onCreated: (p: Product) => void }) {
  const {
    register,
    handleSubmit,
    reset,
    formState: { errors, isSubmitting },
  } = useForm<CreateForm>({ resolver: zodResolver(createSchema) })

  const onSubmit = async (data: CreateForm) => {
    try {
      const product = await productApi.create(data)
      onCreated(product)
      reset()
      toast.success('Product created')
    } catch {
      toast.error('Failed to create product')
    }
  }

  return (
    <Card className="mb-6">
      <CardHeader>
        <CardTitle className="text-base">New Product</CardTitle>
      </CardHeader>
      <form onSubmit={handleSubmit(onSubmit)}>
        <CardContent className="grid gap-4 sm:grid-cols-2">
          <div className="space-y-1">
            <Label htmlFor="name">Name</Label>
            <Input id="name" {...register('name')} />
            {errors.name && <p className="text-sm text-destructive">{errors.name.message}</p>}
          </div>
          <div className="space-y-1">
            <Label htmlFor="price">Price ($)</Label>
            <Input id="price" type="number" step="0.01" min="0" {...register('price')} />
            {errors.price && <p className="text-sm text-destructive">{errors.price.message}</p>}
          </div>
          <div className="space-y-1 sm:col-span-2">
            <Label htmlFor="description">Description</Label>
            <Input id="description" {...register('description')} />
            {errors.description && (
              <p className="text-sm text-destructive">{errors.description.message}</p>
            )}
          </div>
          <div className="space-y-1">
            <Label htmlFor="stockQuantity">Initial Stock</Label>
            <Input id="stockQuantity" type="number" min="0" {...register('stockQuantity')} />
            {errors.stockQuantity && (
              <p className="text-sm text-destructive">{errors.stockQuantity.message}</p>
            )}
          </div>
          <div className="flex items-end">
            <Button type="submit" disabled={isSubmitting}>
              {isSubmitting ? 'Creating…' : 'Create Product'}
            </Button>
          </div>
        </CardContent>
      </form>
    </Card>
  )
}

function AdjustRow({
  product,
  onAdjusted,
  onCancel,
}: {
  product: Product
  onAdjusted: (p: Product) => void
  onCancel: () => void
}) {
  const {
    register,
    handleSubmit,
    reset,
    formState: { errors, isSubmitting },
  } = useForm<AdjustForm>({ resolver: zodResolver(adjustSchema) })

  const onSubmit = async (data: AdjustForm) => {
    try {
      const updated = await productApi.adjustInventory(product.id, data)
      onAdjusted(updated)
      reset()
      toast.success('Inventory adjusted')
    } catch {
      toast.error('Failed to adjust inventory')
    }
  }

  return (
    <tr className="border-t bg-muted/30">
      <td colSpan={4} className="px-4 py-3">
        <form onSubmit={handleSubmit(onSubmit)} className="flex flex-wrap items-start gap-2">
          <div className="space-y-1">
            <Input
              type="number"
              placeholder="Change (e.g. +5 or -2)"
              className="w-44"
              {...register('quantityChange')}
            />
            {errors.quantityChange && (
              <p className="text-xs text-destructive">{errors.quantityChange.message}</p>
            )}
          </div>
          <div className="space-y-1 flex-1 min-w-40">
            <Input placeholder="Reason" {...register('reason')} />
            {errors.reason && (
              <p className="text-xs text-destructive">{errors.reason.message}</p>
            )}
          </div>
          <Button type="submit" size="sm" disabled={isSubmitting}>
            Apply
          </Button>
          <Button type="button" variant="ghost" size="sm" onClick={onCancel}>
            Cancel
          </Button>
        </form>
      </td>
    </tr>
  )
}

// ── Page ──────────────────────────────────────────────────────────────────────

export default function AdminProductsPage() {
  const [products, setProducts] = useState<Product[]>([])
  const [loading, setLoading] = useState(true)
  const [showCreate, setShowCreate] = useState(false)
  const [adjustingId, setAdjustingId] = useState<string | null>(null)

  useEffect(() => {
    productApi
      .getAll()
      .then(setProducts)
      .catch(() => toast.error('Failed to load products'))
      .finally(() => setLoading(false))
  }, [])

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

      <div className="flex items-center justify-between mb-4">
        <h2 className="text-xl font-semibold">Products ({products.length})</h2>
        <Button size="sm" onClick={() => setShowCreate((v) => !v)}>
          {showCreate ? 'Cancel' : 'Add Product'}
        </Button>
      </div>

      {showCreate && (
        <CreateProductCard
          onCreated={(p) => {
            setProducts((prev) => [p, ...prev])
            setShowCreate(false)
          }}
        />
      )}

      {products.length === 0 ? (
        <p className="text-center py-16 text-muted-foreground">No products yet.</p>
      ) : (
        <div className="border rounded-lg overflow-hidden">
          <table className="w-full text-sm">
            <thead className="bg-muted/50">
              <tr>
                <th className="text-left px-4 py-3 font-medium">Name</th>
                <th className="text-right px-4 py-3 font-medium">Price</th>
                <th className="text-right px-4 py-3 font-medium">Stock</th>
                <th className="px-4 py-3" />
              </tr>
            </thead>
            <tbody>
              {products.map((product) => (
                <Fragment key={product.id}>
                  <tr className="border-t">
                    <td className="px-4 py-3">
                      <div className="font-medium">{product.name}</div>
                      <div className="text-xs text-muted-foreground line-clamp-1">
                        {product.description}
                      </div>
                    </td>
                    <td className="px-4 py-3 text-right">${product.price.toFixed(2)}</td>
                    <td className="px-4 py-3 text-right">
                      <span
                        className={
                          product.stockQuantity === 0
                            ? 'text-destructive font-medium'
                            : product.stockQuantity < 10
                            ? 'text-yellow-600 dark:text-yellow-400 font-medium'
                            : ''
                        }
                      >
                        {product.stockQuantity}
                      </span>
                    </td>
                    <td className="px-4 py-3 text-right">
                      <Button
                        variant="outline"
                        size="sm"
                        onClick={() =>
                          setAdjustingId((id) => (id === product.id ? null : product.id))
                        }
                      >
                        {adjustingId === product.id ? 'Close' : 'Adjust'}
                      </Button>
                    </td>
                  </tr>
                  {adjustingId === product.id && (
                    <AdjustRow
                      product={product}
                      onAdjusted={(updated) => {
                        setProducts((prev) =>
                          prev.map((p) => (p.id === updated.id ? updated : p))
                        )
                        setAdjustingId(null)
                      }}
                      onCancel={() => setAdjustingId(null)}
                    />
                  )}
                </Fragment>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  )
}
