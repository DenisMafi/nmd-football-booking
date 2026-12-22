# Backend – NMD Football Booking

Responsabil: **Denis Todoran** · ASP.NET Core 8 Web API + PostgreSQL (Npgsql)

## Pornire

**Varianta Visual Studio 2022:** deschide `NmdBooking.Api/NmdBooking.Api.csproj` și apasă ▶ (profilul `http`).
Se deschide singur Swagger.

**Varianta din terminal:**

```bash
cd NmdBooking.Api
dotnet run
```

API-ul pornește pe **http://localhost:5080**. Documentația interactivă: **http://localhost:5080/swagger**.

> Baza de date trebuie să fie creată înainte (vezi `database/README.md`).
> Dacă parola ta de PostgreSQL nu e `postgres`, schimb-o în `appsettings.json` → `ConnectionStrings:Default`.

## Endpoint-uri

| Metodă | Adresă | Ce face | Tichet |
|---|---|---|---|
| GET | `/api/fields` | Lista terenurilor + ore libere azi | SCRUM-192 |
| GET | `/api/fields/{id}` | Detaliile unui teren | SCRUM-194 |
| GET | `/api/fields/{id}/slots?date=2026-12-23&duration=60` | Orele unei zile și dacă sunt libere | SCRUM-195 |
| POST | `/api/bookings` | Face o rezervare (409 dacă ora e ocupată) | SCRUM-196, 198 |
| GET | `/api/bookings/my` | Rezervările utilizatorului de test | SCRUM-197 |
| POST | `/api/bookings/{id}/cancel` | Anulează o rezervare viitoare | SCRUM-197 |

Exemplu de corp pentru `POST /api/bookings`:

```json
{ "fieldId": 1, "date": "2026-12-23", "startTime": "19:00", "durationMinutes": 90 }
```

## Structura

```
NmdBooking.Api/
├── Program.cs                  pornirea aplicației: conexiune DB, CORS, Swagger
├── appsettings.json            conexiunea la PostgreSQL, utilizatorul de test
├── Controllers/
│   ├── FieldsController.cs     terenuri și ore libere
│   └── BookingsController.cs   rezervări
├── Data/
│   └── BookingRepository.cs    toate interogările SQL
├── Models/
│   └── Dtos.cs                 ce primește și ce trimite API-ul
└── Services/
    ├── SlotCalculator.cs       calculează orele libere dintr-o zi
    └── LocalTime.cs            conversii între ora României și UTC
```

## Cum funcționează rezervarea dublă

Codul **nu** verifică singur dacă ora e liberă înainte de salvare: încearcă direct `INSERT`.
Dacă ora se suprapune cu altă rezervare, PostgreSQL refuză (constrângerea `no_double_booking`,
cod de eroare `23P01`), iar controller-ul transformă eroarea în răspunsul **409 Conflict**.
Așa regula ține chiar și când doi utilizatori apasă „Rezervă” în aceeași secundă.

## Ce urmează

- Login cu JWT (SCRUM-189, 190) — acum toate rezervările se fac pe „Jucător Demo” (`Demo:UserId` în `appsettings.json`).
- Prețuri de seară/weekend din tabelul `price_rules` (acum se folosește prețul de bază).
