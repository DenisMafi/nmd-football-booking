# Scenariul de prezentare (≈ 5 minute)

## Înainte (cu 10 minute înainte)

1. Resetează baza de date: șterge `nmd_booking`, creeaz-o din nou, rulează `schema.sql` și `seed.sql`
   (așa apar mereu câteva ore ocupate, pentru ziua de azi și mâine).
2. Pornește backend-ul (`dotnet run` în `backend/NmdBooking.Api`).
3. Pornește frontend-ul (`npm run dev` în `frontend`) și deschide http://localhost:5173.

## În timpul prezentării

1. **Lista terenurilor** — „Avem 5 terenuri de test din Oradea. Pentru fiecare vedem
   cartierul, tipul, prețul și câte ore libere are azi.” Scrie `Rogerius` în căutare.
2. **Intră pe „Arena Rogerius · Teren 1”** — arată că orele tăiate sunt deja rezervate.
3. **Alege mâine, 1,5 ore, o oră liberă → Rezervă.** Apare „Rezervare confirmată”,
   iar ora devine tăiată.
4. **Rezervările mele** — rezervarea apare în listă; arată și butonul „Anulează”.
5. **Momentul important — rezervarea dublă:**
   - deschide același teren în **două taburi**, pe aceeași zi;
   - în ambele, alege **aceeași oră liberă**;
   - apasă „Rezervă” în primul tab → confirmată;
   - apasă „Rezervă” în al doilea tab → **„Ora aceasta e deja rezervată”**.
   - Explică: „Regula e pusă direct în baza de date (constrângerea `no_double_booking`),
     deci nici doi utilizatori care apasă în aceeași secundă nu pot lua aceeași oră.”
6. **(Opțional) Swagger** — http://localhost:5080/swagger arată toate endpoint-urile API-ului.
7. **Ce urmează** — arată backlog-ul din Jira: login, partea de proprietar, emailuri, recenzii.

## Dacă ceva nu merge

| Problemă | Soluție |
|---|---|
| În pagină scrie „Nu mă pot conecta la server” | Backend-ul nu rulează: `dotnet run` în `backend/NmdBooking.Api`. |
| Backend-ul dă eroare de conexiune la pornire | PostgreSQL nu rulează sau parola din `appsettings.json` e alta. |
| Lista de terenuri e goală | Nu s-a rulat `seed.sql`. |
