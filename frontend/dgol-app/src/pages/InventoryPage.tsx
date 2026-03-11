import { useState } from 'react'
import { useQuery } from '@tanstack/react-query'
import client from '../api/client'
import styles from './Page.module.css'
import { format } from 'date-fns'
import { it } from 'date-fns/locale'

interface InventoryItem {
  id: number
  customerName?: string
  licensePlate?: string
  quantity: number
  storageLocation: string
  season: string
  depositedAt: string
  status: string
}

export default function InventoryPage() {
  const [page, setPage] = useState(1)
  const [statusFilter, setStatusFilter] = useState('InDeposito')

  const { data, isLoading } = useQuery({
    queryKey: ['inventory', page, statusFilter],
    queryFn: () =>
      client.get('/inventory', { params: { page, pageSize: 20, status: statusFilter || undefined } }).then(r => r.data),
  })

  return (
    <div className={styles.page}>
      <div className={styles.pageHeader}>
        <h2>Magazzino / Deposito</h2>
      </div>

      <div className={styles.filters}>
        <select value={statusFilter} onChange={(e) => { setStatusFilter(e.target.value); setPage(1) }}>
          <option value="">Tutti</option>
          <option value="InDeposito">In deposito</option>
          <option value="Ritirato">Ritirati</option>
        </select>
      </div>

      {isLoading ? (
        <p className={styles.loading}>Caricamento...</p>
      ) : (
        <>
          <table className={styles.table}>
            <thead>
              <tr>
                <th>Cliente</th><th>Targa</th><th>Quantità</th>
                <th>Stagione</th><th>Posizione</th><th>Depositato il</th><th>Stato</th>
              </tr>
            </thead>
            <tbody>
              {data?.items.map((item: InventoryItem) => (
                <tr key={item.id}>
                  <td>{item.customerName ?? '—'}</td>
                  <td><code>{item.licensePlate ?? '—'}</code></td>
                  <td>{item.quantity}</td>
                  <td>{item.season}</td>
                  <td>{item.storageLocation || '—'}</td>
                  <td>{format(new Date(item.depositedAt), 'dd MMM yyyy', { locale: it })}</td>
                  <td>
                    <span style={{
                      background: item.status === 'InDeposito' ? '#dbeafe' : '#d1fae5',
                      padding: '2px 8px', borderRadius: 12, fontSize: 12
                    }}>
                      {item.status === 'InDeposito' ? 'In deposito' : 'Ritirato'}
                    </span>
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
