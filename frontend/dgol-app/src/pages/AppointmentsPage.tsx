import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { Plus, CheckCircle, XCircle } from 'lucide-react'
import { appointmentsApi } from '../api/appointments'
import type { Appointment } from '../types/appointment'
import { format } from 'date-fns'
import { it } from 'date-fns/locale'
import styles from './Page.module.css'

const STATUS_COLORS: Record<string, string> = {
  Programmato: '#dbeafe',
  Completato: '#d1fae5',
  Annullato: '#fee2e2',
}

export default function AppointmentsPage() {
  const qc = useQueryClient()
  const [page, setPage] = useState(1)
  const [statusFilter, setStatusFilter] = useState('')

  const { data, isLoading } = useQuery({
    queryKey: ['appointments', page, statusFilter],
    queryFn: () => appointmentsApi.getAll(page, 20, statusFilter || undefined),
  })

  const statusMutation = useMutation({
    mutationFn: ({ id, status }: { id: number; status: string }) =>
      appointmentsApi.updateStatus(id, status),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['appointments'] }),
  })

  return (
    <div className={styles.page}>
      <div className={styles.pageHeader}>
        <h2>Appuntamenti</h2>
        <button className={styles.btnPrimary}>
          <Plus size={16} /> Nuovo appuntamento
        </button>
      </div>

      <div className={styles.filters}>
        <select value={statusFilter} onChange={(e) => { setStatusFilter(e.target.value); setPage(1) }}>
          <option value="">Tutti gli stati</option>
          <option value="Programmato">Programmato</option>
          <option value="Completato">Completato</option>
          <option value="Annullato">Annullato</option>
        </select>
      </div>

      {isLoading ? (
        <p className={styles.loading}>Caricamento...</p>
      ) : (
        <>
          <table className={styles.table}>
            <thead>
              <tr>
                <th>Cliente</th><th>Targa</th><th>Veicolo</th>
                <th>Data</th><th>Servizio</th><th>Stato</th><th>Azioni</th>
              </tr>
            </thead>
            <tbody>
              {data?.items.map((a: Appointment) => (
                <tr key={a.id}>
                  <td>
                    <div>{a.customerName}</div>
                    <div style={{ fontSize: 12, color: 'var(--text-muted)' }}>{a.customerPhone}</div>
                  </td>
                  <td><code>{a.licensePlate}</code></td>
                  <td>{a.vehicleModel}</td>
                  <td>{format(new Date(a.scheduledAt), 'dd MMM yyyy HH:mm', { locale: it })}</td>
                  <td>{a.serviceType}</td>
                  <td>
                    <span style={{ background: STATUS_COLORS[a.status] ?? '#f3f4f6', padding: '2px 8px', borderRadius: 12, fontSize: 12 }}>
                      {a.status}
                    </span>
                  </td>
                  <td style={{ display: 'flex', gap: 6 }}>
                    {a.status === 'Programmato' && (
                      <>
                        <button
                          className={styles.btnSuccess}
                          title="Completato"
                          onClick={() => statusMutation.mutate({ id: a.id, status: 'Completato' })}
                        >
                          <CheckCircle size={14} />
                        </button>
                        <button
                          className={styles.btnDanger}
                          title="Annulla"
                          onClick={() => statusMutation.mutate({ id: a.id, status: 'Annullato' })}
                        >
                          <XCircle size={14} />
                        </button>
                      </>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>

          <div className={styles.pagination}>
            <button disabled={page === 1} onClick={() => setPage(p => p - 1)}>← Prec</button>
            <span>Pagina {page} / {data?.totalPages ?? 1}</span>
            <button disabled={!data?.hasNextPage} onClick={() => setPage(p => p + 1)}>Succ →</button>
          </div>
        </>
      )}
    </div>
  )
}
