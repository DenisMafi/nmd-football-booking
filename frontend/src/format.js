// Texte și formatări afișate în pagină.

export const surfaceLabel = {
  synthetic: 'Sintetic',
  natural_grass: 'Iarbă naturală',
  indoor_parquet: 'Parchet',
  indoor_synthetic: 'Sintetic',
}

export const formatPrice = (value) =>
  `${Number(value).toLocaleString('ro-RO', { maximumFractionDigits: 2 })} lei`

const dayNames = ['Dum', 'Lun', 'Mar', 'Mie', 'Joi', 'Vin', 'Sâm']
const monthNames = ['ian', 'feb', 'mar', 'apr', 'mai', 'iun', 'iul', 'aug', 'sep', 'oct', 'nov', 'dec']

// "2026-12-23" fără probleme de fus orar
export const toIsoDate = (d) =>
  `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`

export function nextDays(count) {
  const days = []
  const today = new Date()
  for (let i = 0; i < count; i++) {
    const d = new Date(today.getFullYear(), today.getMonth(), today.getDate() + i)
    days.push({
      iso: toIsoDate(d),
      dayName: i === 0 ? 'Azi' : dayNames[d.getDay()],
      dayNumber: d.getDate(),
    })
  }
  return days
}

export function formatDate(iso) {
  const [y, m, d] = iso.split('-').map(Number)
  const date = new Date(y, m - 1, d)
  return `${dayNames[date.getDay()]} ${d} ${monthNames[m - 1]}`
}
