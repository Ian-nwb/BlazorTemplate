# 🚀 Blazor Full Stack: The MERN Developer's Guide

Welcome to the .NET ecosystem. This project is structured to feel familiar if you're coming from a **MERN** (MongoDB, Express, React, Node.js) background — but with the power of **C#**, **Blazor**, and **SQLite**.

---

## 📂 Folder Equivalents (MERN vs. Blazor)

If you're looking for your usual MERN folders, here's where they live now:

| MERN Folder | Blazor / .NET 10 Folder | Description |
|---|---|---|
| `client/src/components` | `Components/` | Your Razor components (the "React" bits). |
| `client/src/pages` | `Components/Pages/` | Components with a `@page` route (the "React Router" bits). |
| `server/models/` | `Models/` | Your C# classes (the "Mongoose Schemas"). |
| `server/config/db.js` | `Data/` | Contains `AppDbContext.cs` — the EF Core connection logic. |
| `server/routes/` | `Program.cs` | Minimal APIs or Controllers are defined and registered here. |
| `.env` | `appsettings.json` | JSON-based configuration and connection strings. |
| `public/` | `wwwroot/` | Static files (CSS, JS, images). |
| `package.json` | `*.csproj` | XML file managing your NuGet packages (npm equivalents). |

> **Note:** Unlike `package.json`, the `.csproj` file is rarely edited by hand. Use `dotnet add package <PackageName>` instead of `npm install`.

---

## 🛠 Step-by-Step: Setting Up the Last Pieces

You have the base project, but to make it a true "MERN-like" full-stack setup, make sure these folders and files exist.

### 1. Create the Core Folders

If you haven't yet, create these in your root directory:

- **`Models/`** — Create a C# class here (e.g., `User.cs`).
- **`Data/`** — Create your `AppDbContext.cs` here.

**Example `User.cs`:**

```csharp
namespace BlazorFullStack.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
```

**Example `AppDbContext.cs`:**

```csharp
using Microsoft.EntityFrameworkCore;
using BlazorFullStack.Models;

namespace BlazorFullStack.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
}
```

### 2. Prepare the SQLite Persistence Volume

Because we are using Docker, create a folder named `sqlite_data/` in your root directory:

```
BlazorFullStack/
├── sqlite_data/        ← create this (leave it empty)
├── Components/
├── Models/
├── Data/
├── Program.cs
└── ...
```

- This folder will be **empty at first**.
- Once you run Docker, your `app.db` file will appear here automatically.
- This is the equivalent of a local MongoDB data directory.

### 3. Register EF Core in `Program.cs`

Add the following before `app.Run()`:

```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=sqlite_data/app.db"));
```

And ensure the database is migrated on startup:

```csharp
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}
```

---

## 🔍 How to View the Database (SQLite Viewer)

Unlike MongoDB, which requires a separate Compass app or container, SQLite is just a **local file**. You have two ways to inspect your data:

### Option A: VS Code Extension *(Recommended)*

1. Open the Extensions panel (`Ctrl+Shift+X`).
2. Search for and install **"SQLite Viewer"** by *qwtel*, or **"SQLite Explorer"**.
3. Navigate to your `sqlite_data/` folder in the sidebar.
4. Click on `app.db`.
5. Your tables and rows will appear directly inside VS Code — no separate app needed.

### Option B: Standalone GUI

1. Download **[DB Browser for SQLite](https://sqlitebrowser.org/)** (free, cross-platform).
2. Open the app and drag your `app.db` file into it.
3. Browse tables, run SQL queries, and edit data visually.

---

## 🚀 Running the Project

### The Docker Way *(Production-like)*

```bash
# Build and start the app with its volume
docker-compose up -d
```

The UI will be available at: **http://localhost:8080**

To stop the app:

```bash
docker-compose down
```

### The Dev Way *(Fast Refresh)*

```bash
# Run with Hot Reload (like `npm run dev`)
dotnet watch
```

Hot Reload will automatically recompile and refresh the browser when you save a `.razor` or `.cs` file — similar to Vite's HMR.

---

## 🔄 EF Core Migrations (The "Schema" Workflow)

Coming from Mongoose, you're used to schemas being applied automatically. In EF Core, you manage schema changes explicitly with **migrations** — think of them like version-controlled SQL scripts.

```bash
# 1. Create a new migration (like writing a schema change)
dotnet ef migrations add InitialCreate

# 2. Apply it to the database
dotnet ef database update
```

> **When do you need a new migration?** Every time you add, remove, or change a property on a model class.

---

## 📝 Troubleshooting for MERN Devs

| Problem | Fix |
|---|---|
| **Missing table error** | Run `dotnet ef migrations add InitialCreate`, then make sure `db.Database.Migrate()` is called in `Program.cs`. |
| **Port conflict** | If port `8080` is taken, change the left side of the `ports` mapping in `docker-compose.yml` (e.g., `9000:8080`). |
| **`dotnet ef` not found** | Install the EF Core CLI tool: `dotnet tool install --global dotnet-ef`. |
| **Hot Reload not working** | Make sure you're using `dotnet watch`, not just `dotnet run`. |
| **`app.db` not appearing** | Confirm `sqlite_data/` exists in the root and that `db.Database.Migrate()` runs on startup. |

---

## 📦 Key NuGet Packages (Your `npm install` Equivalents)

```bash
# Entity Framework Core + SQLite
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Design

# (Optional) API endpoint documentation
dotnet add package Microsoft.AspNetCore.OpenApi
```

---

> **Tip for React devs:** Razor components use a similar mental model to React — `@code {}` is your component logic, `StateHasChanged()` is like calling `setState()`, and `@inject` is like a hook importing a service. You'll feel at home quickly.