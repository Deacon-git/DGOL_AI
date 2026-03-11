import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { Plus, Search, Trash2 } from 'lucide-react'
import { tiresApi } from '../api/tires'
import type { Tire } from '../types/tire'
import styles from './Page.module.css'

const SEASONS = ['', 'Estate', 'Inverno', 'AllSeason']

export default function TiresPage() {
  const qc = useQueryClient()
  const [page, setPage] = useState(1)
  const [season, setSeason] = useState('')
  const [searchQ, setSearchQ] = useState('')

  const { data, isLoading } = useQuery({
    queryKey: ['tires', page, season],
    queryFn: () => tiresApi.getAll(page, 20, season || undefined),
  })

  const deleteMutation = useMutation({
    mutationFn: tiresApi.delete,
    onSuccess: () => qc.invalidateQueries({ queryKey: ['tires'] }),
  })

  return (
    <div className={styles.page}>
      <div className={styles.pageHeader}>
        <h2>Pneumatici</h2>
        <button className={styles.btnPrimary}>
          <Plus size={16} /> Nuovo pneumatico
        </button>
      </div>

      <div className={styles.filters}>
        <div className={styles.searchBox}>
          <Search size={16} />
          <input
            placeholder="Cerca marca, modello..."
            value={searchQ}
            onChange={(e) => setSearchQ(e.target.value)}
          />
        </div>
        <select value={season} onChange={(e) => { setSeason(e.target.value); setPage(1) }}>
          {SEASONS.map((s) => (
            <option key={s} value={s}>{s || 'Tutte le stagioni'}</option>
          ))}
        </select>
      </div>

      {isLoading ? (
        <p className={styles.loading}>Caricamento...</p>
      ) : (
        <>
          <table className={styles.table}>
            <thead>
              <tr>
                <th>Marca</th><th>Modello</th><th>Misura</th>
                <th>Stagione</th><th>Prezzo vendita</th><th>Stock</th><th></th>
              </tr>
            </thead>
            <tbody>
              {data?.items.map((t: Tire) => (
                <tr key={t.id}>
                  <td>{t.brand}</td>
                  <td>{t.model}</td>
                  <td><code>{t.size}</code></td>
                  <td><SeasonBadge season={t.season} /></td>
                  <td>€ {t.salePrice.toFixed(2)}</td>
                  <td>{t.stockQuantity}</td>
                  <td>
                    <button
                      className={styles.btnDanger}
                      onClick={() => deleteMutation.mutate(t.id)}
                    >
                      <Trash2 size={14} />
                    </button>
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

function SeasonBadge({ season }: { season: string }) {
  const colors: Record<string, string> = {
    Estate: '#fef3c7',
    Inverno: '#dbeafe',
    AllSeason: '#d1fae5',
  }
  return (
    <span style={{ background: colors[season] ?? '#f3f4f6', padding: '2px 8px', borderRadius: 12, fontSize: 12 }}>
      {season}
    </span>
  )
}
