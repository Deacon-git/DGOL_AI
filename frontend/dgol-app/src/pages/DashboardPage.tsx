import { useQuery } from '@tanstack/react-query'
import { PieChart, Pie, Cell, BarChart, Bar, XAxis, YAxis, Tooltip, ResponsiveContainer, Legend } from 'recharts'
import { statsApi } from '../api/stats'
import styles from './DashboardPage.module.css'

const SEASON_COLORS: Record<string, string> = {
  Estate: '#f59e0b',
  Inverno: '#3b82f6',
  AllSeason: '#10b981',
}

function StatCard({ label, value, sub }: { label: string; value: string | number; sub?: string }) {
  return (
    <div className={styles.card}>
      <div className={styles.cardValue}>{value}</div>
      <div className={styles.cardLabel}>{label}</div>
      {sub && <div className={styles.cardSub}>{sub}</div>}
    </div>
  )
}

export default function DashboardPage() {
  const { data: stats, isLoading } = useQuery({
    queryKey: ['stats-dashboard'],
    queryFn: statsApi.dashboard,
  })

  const { data: monthly } = useQuery({
    queryKey: ['stats-monthly'],
    queryFn: statsApi.appointmentsByMonth,
  })

  const { data: seasons } = useQuery({
    queryKey: ['stats-seasons'],
    queryFn: statsApi.tiresBySeason,
  })

  if (isLoading) return <div className={styles.loading}>Caricamento...</div>

  return (
    <div className={styles.page}>
      <h2 className={styles.title}>Dashboard</h2>

      <div className={styles.stats}>
        <StatCard label="Pneumatici a catalogo" value={stats?.totalTires ?? 0} />
        <StatCard label="Pezzi in stock" value={stats?.totalStock ?? 0} />
        <StatCard label="Appuntamenti oggi" value={stats?.appointmentsToday ?? 0} />
        <StatCard label="App. questo mese" value={stats?.appointmentsThisMonth ?? 0} />
        <StatCard label="Gomme in deposito" value={stats?.itemsInDeposit ?? 0} />
        <StatCard
          label="Fatturato mese"
          value={`€ ${(stats?.revenueThisMonth ?? 0).toLocaleString('it-IT', { minimumFractionDigits: 2 })}`}
          sub={`${stats?.invoicesThisMonth ?? 0} fatture emesse`}
        />
      </div>

      <div className={styles.charts}>
        {monthly && monthly.length > 0 && (
          <div className={styles.chartBox}>
            <h3>Appuntamenti ultimi 6 mesi</h3>
            <ResponsiveContainer width="100%" height={220}>
              <BarChart data={monthly}>
                <XAxis dataKey="month" fontSize={12} />
                <YAxis fontSize={12} />
                <Tooltip />
                <Legend />
                <Bar dataKey="total" name="Totale" fill="var(--primary)" radius={[4,4,0,0]} />
                <Bar dataKey="completed" name="Completati" fill="var(--success)" radius={[4,4,0,0]} />
              </BarChart>
            </ResponsiveContainer>
          </div>
        )}

        {seasons && seasons.length > 0 && (
          <div className={styles.chartBox}>
            <h3>Pneumatici per stagione</h3>
            <ResponsiveContainer width="100%" height={220}>
              <PieChart>
                <Pie
                  data={seasons}
                  dataKey="count"
                  nameKey="season"
                  cx="50%"
                  cy="50%"
                  outerRadius={80}
                  label={({ season, percent }) =>
                    `${season} ${(percent * 100).toFixed(0)}%`
                  }
                >
                  {seasons.map((entry) => (
                    <Cell
                      key={entry.season}
                      fill={SEASON_COLORS[entry.season] ?? '#6b7280'}
                    />
                  ))}
                </Pie>
                <Tooltip />
              </PieChart>
            </ResponsiveContainer>
          </div>
        )}
      </div>
    </div>
  )
}
