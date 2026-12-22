// SCRUM-192: lista terenurilor din Oradea
import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { api } from '../api.js'
import { formatPrice, surfaceLabel } from '../format.js'
import { PitchIllustration } from '../components/Icons.jsx'

export default function FieldsPage() {
  const [fields, setFields] = useState(null)
  const [error, setError] = useState('')
  const [search, setSearch] = useState('')

  useEffect(() => {
    api.getFields().then(setFields).catch((e) => setError(e.message))
  }, [])

  const q = search.trim().toLowerCase()
  const visible = (fields ?? []).filter((f) =>
    !q || `${f.venueName} ${f.name} ${f.area}`.toLowerCase().includes(q))

  return (
    <section>
      <div className="page-head">
        <h1>Unde joci azi?</h1>
        <p className="muted">Toate terenurile de fotbal din Oradea, într-un singur loc.</p>
      </div>

      <label className="search">
        <span className="sr-only">Caută teren sau cartier</span>
        <input type="search" placeholder="Caută teren sau cartier (ex. Rogerius)"
          value={search} onChange={(e) => setSearch(e.target.value)} />
      </label>

      {error && <p className="alert alert-error">{error}</p>}
      {!fields && !error && <p className="muted">Se încarcă terenurile…</p>}
      {fields && <p className="muted small">{visible.length} terenuri găsite</p>}

      <div className="field-grid">
        {visible.map((f) => (
          <Link key={f.id} to={`/teren/${f.id}`} className="field-card">
            <div className="field-thumb"><PitchIllustration className="pitch" /></div>
            <div className="field-body">
              <h2>{f.venueName} · {f.name}</h2>
              <p className="muted small">{f.area}</p>
              <p className="muted small">
                {f.size} · {surfaceLabel[f.surface] ?? f.surface} · {f.isIndoor ? 'acoperit' : 'exterior'}
              </p>
              <div className="field-foot">
                <span className="price">{formatPrice(f.pricePerHour)} <span className="muted small">/oră</span></span>
                <span className={f.freeSlotsToday > 0 ? 'badge' : 'badge badge-off'}>
                  {f.freeSlotsToday > 0 ? `${f.freeSlotsToday} ore libere azi` : 'Plin azi'}
                </span>
              </div>
            </div>
          </Link>
        ))}
      </div>
    </section>
  )
}
