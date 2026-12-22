// Iconițe simple, desenate în SVG (fără bibliotecă externă).

export function BallIcon() {
  return (
    <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor"
      strokeWidth="1.8" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
      <circle cx="12" cy="12" r="9" />
      <path d="M12 7l4 3-1.5 4.5h-5L8 10z" />
      <path d="M12 3v4M16 10l4.5-1.5M14.5 14.5l2.5 4M9.5 14.5l-2.5 4M8 10L3.5 8.5" />
    </svg>
  )
}

export function PitchIllustration({ className }) {
  return (
    <svg className={className} viewBox="0 0 72 48" fill="none" stroke="#fff"
      strokeOpacity="0.7" strokeWidth="1.2" aria-hidden="true">
      <rect x="2" y="2" width="68" height="44" />
      <path d="M36 2v44" />
      <circle cx="36" cy="24" r="7" />
      <rect x="2" y="14" width="9" height="20" />
      <rect x="61" y="14" width="9" height="20" />
    </svg>
  )
}

export function BackIcon() {
  return (
    <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor"
      strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
      <path d="M15 5l-7 7 7 7" />
    </svg>
  )
}

export function CheckIcon() {
  return (
    <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor"
      strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">
      <circle cx="12" cy="12" r="9" />
      <path d="M8 12.5l2.5 2.5L16 9.5" />
    </svg>
  )
}
