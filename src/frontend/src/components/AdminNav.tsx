import { NavLink } from 'react-router-dom'

export default function AdminNav() {
  const linkClass = ({ isActive }: { isActive: boolean }) =>
    `px-3 py-1.5 text-sm font-medium transition-colors border-b-2 -mb-px ${
      isActive
        ? 'text-foreground border-foreground'
        : 'text-muted-foreground border-transparent hover:text-foreground'
    }`

  return (
    <div className="flex gap-1 border-b mb-6">
      <NavLink to="/admin/products" className={linkClass}>
        Products
      </NavLink>
      <NavLink to="/admin/orders" className={linkClass}>
        Orders
      </NavLink>
    </div>
  )
}
