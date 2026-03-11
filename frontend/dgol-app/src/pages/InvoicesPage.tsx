import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { CheckCircle } from 'lucide-react'
import client from '../api/client'
import styles from './Page.module.css'
import { format } from 'date-fns'
import { it } from 'date-fns/locale'

interface Invoice {
  id: number
  invoiceNumber: string
  customerName: string
  total: number
  status: string
  issuedAt: string
}

const STATUS_COLORS: Record<string, string> = {
  Bozza: '#f3f4f6',
  Emessa: '#dbeafe',
  Pagata: '#d1fae5',
  Annullata: '#fee2e2',
}

export default function InvoicesPage() {
  const qc = useQueryClient()
  const [page, setPage] = useState(1)
  const [statusFilter, setStatusFilter] = useState('')

  const { data, isLoading } = useQuery({
    queryKey: ['invoices', page, statusFilter],
    queryFn: () =>
      client.get('/invoices', { params: { page, pageSize: 20, status: statusFilter || undefined } }).then(r => r.data),
  })

  const paidMutation = useMutation({
    mutationFn: (id: number) =>
      client.patch(`/invoices/${id}/status`, { status: 'Pagata' }),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['invoices'] }),
  })

  return (
    <div className={styles.page}>
      <div className={styles.pageHeader}>
        <h2>Fatture</h2>
      </div>

      <div className={styles.filters}>
        <select value={statusFilter} onChange={(e) => { setStatusFilter(e.target.value); setPage(1) }}>
          <option value="">Tutti gli stati</option>
          <option value="Bozza">Bozza</option>
          <option value="Emessa">Emessa</option>
          <option value="Pagata">Pagata</option>
          <option value="Annullata">Annullata</option>
        </select>
      </div>

      {isLoading ? (
        <p className={styles.loading}>Caricamento...</p>
      ) : (
        <>
          <table className={styles.table}>
            <thead>
              <tr>
                <th>N° Fattura</th><th>Cliente</th><th>Totale</th>
                <th>Data emissione</th><th>Stato</th><th>Azioni</th>
              </tr>
            </thead>
            <tbody>
              {data?.items.map((inv: Invoice) => (
                <tr key={inv.id}>
                  <td><code>{inv.invoiceNumber}</code></td>
                  <td>{inv.customerName}</td>
                  <td>€ {inv.total.toFixed(2)}</td>
                  <td>{format(new Date(inv.issuedAt), 'dd MMM yyyy', { locale: it })}</td>
                  <td>
                    <span style={{ background: STATUS_COLORS[inv.status] ?? '#f3f4f6', padding: '2px 8px', borderRadius: 12, fontSize: 12 }}>
                      {inv.status}
                    </span>
                  </td>
                  <td>
                    {inv.status === 'Emessa' && (
                      <button
                        className={styles.btnSuccess}
                        title="Segna come pagata"
                        onClick={() => paidMutation.mutate(inv.id)}
                      >
                        <CheckCircle size={14} />
                      </button>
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
