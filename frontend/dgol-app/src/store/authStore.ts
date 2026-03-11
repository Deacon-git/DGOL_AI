import { create } from 'zustand'
import { persist } from 'zustand/middleware'

interface AuthState {
  token: string | null
  username: string | null
  role: string | null
  expiresAt: string | null
  setAuth: (token: string, username: string, role: string, expiresAt: string) => void
  logout: () => void
}

export const useAuthStore = create<AuthState>()(
  persist(
    (set) => ({
      token: null,
      username: null,
      role: null,
      expiresAt: null,
      setAuth: (token, username, role, expiresAt) =>
        set({ token, username, role, expiresAt }),
      logout: () =>
        set({ token: null, username: null, role: null, expiresAt: null }),
    }),
    { name: 'dgol-auth' }
  )
)
