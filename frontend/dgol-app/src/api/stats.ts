import client from './client'

export interface DashboardStats {
  totalTires: number
  totalStock: number
  appointmentsToday: number
  appointmentsThisMonth: number
  itemsInDeposit: number
  invoicesThisMonth: number
  revenueThisMonth: number
}

export const statsApi = {
  dashboard: () =>
    client.get<DashboardStats>('/stats/dashboard').then((r) => r.data),

  appointmentsByMonth: () =>
    client.get<{ month: string; total: number; completed: number }[]>('/stats/appointments-by-month').then((r) => r.data),

  tiresBySeason: () =>
    client.get<{ season: string; count: number; totalStock: number }[]>('/stats/tires-by-season').then((r) => r.data),
}
