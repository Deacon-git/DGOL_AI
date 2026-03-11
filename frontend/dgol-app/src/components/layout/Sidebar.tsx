import { NavLink } from 'react-router-dom'
import { LayoutDashboard, CircleDot, CalendarDays, Archive, FileText } from 'lucide-react'
import styles from './Sidebar.module.css'

const links = [
  { to: '/dashboard',    icon: LayoutDashboard, label: 'Dashboard'   },
  { to: '/tires',        icon: CircleDot,        label: 'Pneumatici'  },
  { to: '/appointments', icon: CalendarDays,     label: 'Appuntamenti'},
  { to: '/inventory',    icon: Archive,          label: 'Magazzino'   },
  { to: '/invoices',     icon: FileText,         label: 'Fatture'     },
]

export default function Sidebar() {
  return (
    <aside className={styles.sidebar}>
      <div className={styles.logo}>
        <CircleDot size={28} />
        <span>DGOL</span>
      </div>
      <nav className={styles.nav}>
        {links.map(({ to, icon: Icon, label }) => (
          <NavLink
            key={to}
            to={to}
            className={({ isActive }) =>
              `${styles.link} ${isActive ? styles.active : ''}`
            }
          >
            <Icon size={18} />
            <span>{label}</span>
          </NavLink>
        ))}
      </nav>
    </aside>
  )
}
