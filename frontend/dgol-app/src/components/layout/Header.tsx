import { LogOut, User } from 'lucide-react'
import { useNavigate } from 'react-router-dom'
import { useAuthStore } from '../../store/authStore'
import styles from './Header.module.css'

export default function Header() {
  const { username, logout } = useAuthStore()
  const navigate = useNavigate()

  const handleLogout = () => {
    logout()
    navigate('/login')
  }

  return (
    <header className={styles.header}>
      <div className={styles.spacer} />
      <div className={styles.user}>
        <User size={16} />
        <span>{username}</span>
        <button onClick={handleLogout} className={styles.logoutBtn} title="Esci">
          <LogOut size={16} />
        </button>
      </div>
    </header>
  )
}
