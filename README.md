# Cheltuieli – Expense Tracker (Monorepo)

- /api → ASP.NET Core Web API (CRUD: cheltuieli + categorii, filtre, rapoarte)
- /ui  → Razor Pages UI (filtreleme, analiz, toplamlar, CRUD)

## Çalıştırma
### API
cd api
dotnet restore
dotnet ef database update
dotnet run   # https://localhost:7068/swagger

### UI
cd ui
dotnet restore
dotnet run   # https://localhost:7093
