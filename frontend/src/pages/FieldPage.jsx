// SCRUM-194 (detalii teren), SCRUM-195 (ore libere), SCRUM-196 (rezervare)
import { useCallback, useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { api } from '../api.js'
import { formatDate, formatPrice, nextDays, surfaceLabel } from '../format.js'
import { BackIcon, CheckIcon, PitchIllustration } from '../components/Icons.jsx'

const days = nextDays(7)

export default function FieldPage() {
  const { id } = useParams()
  const [field, setField] = useState(null)
  const [date, setDate] = useState(days[0].iso)
  const [duration, setDuration] = useState(60)
  const [slots, setSlots] = useState(null)
  const [selected, setSelected] = useState(null)
  const [error, setError] = useState('')
  const [booking, setBooking] = useState(null)
  const [saving, setSaving] = useState(false)

  useEffect(() => {
    api.getField(id).then(setField).catch((e) => setError(e.message))
  }, [id])

  const loadSlots = useCallback(() => {
    setSlots(null)
    setSelected(null)
    return api.getSlots(id, date, duration).then(setSlots).catch((e) => setError(e.message))
  }, [id, date, duration])

  useEffect(() => { loadSlots() }, [loadSlots])

  async function book() {
    if (!selected) return
    setSaving(true)
    setError('')
    setBooking(null)
    try {
      const created = await api.createBooking({
        fieldId: Number(id), date, startTime: selected.start, durationMinutes: duration,
      })
      setBooking(created)
    } catch (e) {
      // 409 = ora a fost luată între timp (regula no_double_booking din baza de date)
      setError(e.message)
    } finally {
      setSaving(false)
      loadSlots()
    }
  }

  if (!field) {
    return error ? <p className="alert alert-error">{error}</p> : <p className="muted">Se încarcă…</p>
  }

  const price = selected ? field.pricePerHour * duration / 60 : null

  return (
    <section className="field-page">
      <Link to="/" className="back"><BackIcon /> Înapoi la terenuri</Link>

      <div className="hero">
        <PitchIllustration className="hero-pitch" />
      </div>

      <div className="page-head">
        <h1>{field.venueName} · {field.name}</h1>
        <p className="muted">{field.address}, {field.area}</p>
        <div className="chips">
          <span className="chip">{field.size}</span>
          <span className="chip">{surfaceLabel[field.surface] ?? field.surface}</span>
          <span className="chip">{field.isIndoor ? 'Acoperit' : 'Exterior'}</span>
          <span className="chip">{formatPrice(field.pricePerHour)} / oră</span>
        </div>
        {(field.venueDescription || field.description) && (
          <p className="muted">{[field.venueDescription, field.description].filter(Boolean).join(' ')}</p>
        )}
      </div>

      {booking && (
        <div className="alert alert-success" role="status">
          <CheckIcon />
          <div>
            <strong>Rezervare confirmată!</strong>
            <div>{formatDate(booking.date)}, {booking.start}–{booking.end} · {formatPrice(booking.totalPrice)}.{' '}
              <Link to="/rezervari">Vezi rezervările mele</Link></div>
          </div>
        </div>
      )}
      {error && <p className="alert alert-error" role="alert">{error}</p>}

      <h2 className="section-title">Alege ziua</h2>
      <div className="days">
        {days.map((d) => (
          <button key={d.iso} type="button"
            className={d.iso === date ? 'day active' : 'day'}
            onClick={() => { setDate(d.iso); setBooking(null); setError('') }}>
            <span className="small">{d.dayName}</span>
            <strong>{d.dayNumber}</strong>
          </button>
        ))}
      </div>

      <div className="slot-head">
        <h2 className="section-title">Ora de început</h2>
        <div className="toggle" role="group" aria-label="Durata">
          {[60, 90].map((m) => (
            <button key={m} type="button" className={m === duration ? 'active' : ''}
              onClick={() => setDuration(m)}>
              {m === 60 ? '1 oră' : '1,5 ore'}
            </button>
          ))}
        </div>
      </div>

      {!slots && <p className="muted">Se încarcă orele…</p>}
      {slots && slots.length === 0 && <p className="muted">Terenul e închis în ziua aleasă.</p>}
      {slots && slots.length > 0 && (
        <>
          <div className="slots">
            {slots.map((s) => (
              <button key={s.start} type="button" disabled={!s.available}
                className={selected?.start === s.start ? 'slot active' : 'slot'}
                onClick={() => setSelected(s)}
                aria-label={s.available ? `${s.start}, liber` : `${s.start}, ocupat`}>
                {s.start}
              </button>
            ))}
          </div>
          <p className="muted small">Orele tăiate sunt ocupate sau au trecut.</p>
        </>
      )}

      <div className="summary">
        <div>
          <div className="muted small">
            {selected ? `${formatDate(date)} · ${selected.start}–${selected.end}` : 'Alege o oră liberă'}
          </div>
          <div className="price big">{price !== null ? formatPrice(price) : '—'}</div>
        </div>
        <button type="button" className="btn-primary" disabled={!selected || saving} onClick={book}>
          {saving ? 'Se rezervă…' : 'Rezervă'}
        </button>
      </div>
    </section>
  )
}
