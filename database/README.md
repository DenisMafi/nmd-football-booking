# Baza de date – NMD Football Booking

Responsabil: **Alexia Molnar** (SCRUM-188)

## Ce conține

| Fișier | Ce e |
|---|---|
| `schema.sql` | Creează cele 10 tabele în PostgreSQL (useri, baze sportive, terenuri, program, prețuri, rezervări, recenzii, notificări). |
| `seed.sql` | Date de test pentru demo: 4 baze sportive, 5 terenuri, programul și câteva rezervări existente. |
| `nmd-er-diagram.drawio` | Diagrama ER. Se deschide pe [app.diagrams.net](https://app.diagrams.net) → File → Open from → Device. |

## Regula importantă: fără rezervări duble

Tabelul `bookings` are constrângerea `no_double_booking`: două rezervări active
pe același teren **nu se pot suprapune**, nici dacă doi jucători apasă „Rezervă”
în aceeași secundă. Regula e în baza de date, nu doar în cod.
Rezervările pot fi doar de **60 sau 90 de minute**.

## Instalare (o singură dată)

1. Instalează **PostgreSQL 16** de pe https://www.postgresql.org/download/
   (la instalare, parola pentru utilizatorul `postgres` pune-o `postgres`,
   sau schimb-o apoi în `backend/NmdBooking.Api/appsettings.json`).
2. Deschide **pgAdmin** (vine cu instalarea).
3. Click dreapta pe *Databases* → *Create* → *Database…* → nume: `nmd_booking`.
4. Click pe `nmd_booking` → *Tools* → *Query Tool*.
5. Deschide `schema.sql`, apasă **Run** (▶).
6. Deschide `seed.sql`, apasă **Run** (▶).

Gata. Ca test, rulează în Query Tool:

```sql
SELECT * FROM v_field_list;
```

Trebuie să apară 5 terenuri.

## Din linia de comandă (variantă)

```bash
createdb -U postgres nmd_booking
psql -U postgres -d nmd_booking -f schema.sql
psql -U postgres -d nmd_booking -f seed.sql
```

> Pentru a reseta baza de date (de ex. înainte de demo): șterge baza `nmd_booking`,
> creeaz-o din nou și rulează iar cele două fișiere.
