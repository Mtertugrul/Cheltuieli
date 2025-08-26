# 💰 Cheltuieli – Expense Tracker (Monorepo)

Cheltuieli is a full-stack **Expense Tracking Application** built with **ASP.NET Core Web API** and **Razor Pages UI**.  
The project is organized as a **monorepo**:

- **`/api`** → ASP.NET Core Web API (CRUD: expenses, categories, reports, filtering)  
- **`/ui`** → Razor Pages UI (user interface for analysis, totals, CRUD)  

## 📂 Project Structure
Cheltuieli/
├── api/ # Backend (ASP.NET Core Web API, EF Core, Swagger)
├── ui/ # Frontend (Razor Pages UI)
├── .gitignore # Git ignore rules
├── LICENSE # MIT License
└── README.md # Project documentation
## 🚀 Setup & Run
### 1️⃣ API (Backend)
```bash
cd api
dotnet restore
dotnet ef database update
dotnet run
🔗 Swaggr UI: https://localhost:7068/swagger
2️⃣ UI (Frontend)
cd ui
dotnet restore
dotnet run
🔗 Application: https://localhost:7093
🛠️ Technologies
Backend: ASP.NET Core Web API, Entity Framework Core
Frontend: Razor Pages, Bootstrap, jQuery
Database: SQL Server (EF Core Code First)
Tools: Swagger, EF Core Migrations
📌 Features
✅ Expense (Cheltuială) CRUD operations
✅ Category management
✅ Reports by category
✅ Expense filtering & analysis
✅ Modern UI (Razor Pages + Bootstrap)
📜 License
This project is licensed under the MIT License.
