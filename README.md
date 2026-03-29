# CLASHCORE

> LoL Amateur Tournament Platform — ASP.NET Core MVC

---

## Stack

- **Framework:** ASP.NET Core MVC (.NET 8)
- **Database:** SQL Server (EF Core)
- **Auth:** ASP.NET Identity
- **UI:** TailwindCSS + DaisyUI
- **Stats:** Riot Games API (League of Legends)

---

## Setup

### 1. Clone

```bash
git clone https://github.com/your-username/Clashcore.git
cd Clashcore
```

### 2. Configure secrets locally

Copy the example config and fill in your values:

```bash
copy appsettings.Development.json.example appsettings.Development.json
```

Then edit `appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=clashcore;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  },
  "RiotApi": {
    "ApiKey": "RGAPI-your-dev-key-here"
  }
}
```

> **Note:** `appsettings.Development.json` is gitignored — your secrets stay local.

### 3. Get a Riot API Key

1. Go to [developer.riotgames.com](https://developer.riotgames.com)
2. Sign in with your Riot account
3. Copy the **Development API Key** (valid 24 hours)
4. Paste into `appsettings.Development.json`

### 4. Run migrations

```bash
dotnet ef database update
```

### 5. Run the app

```bash
dotnet run
```

App runs at: `http://localhost:5000`

---

## Riot API Region Config

Edit `appsettings.json` to change server:

| Server | `Region` | `RegionalRoute` |
|--------|----------|-----------------|
| Vietnam | `vn2` | `sea` |
| EU West | `euw1` | `europe` |
| North America | `na1` | `americas` |
| Korea | `kr` | `asia` |

---

## LoL Stats Feature

Users can link their Riot account on the **Settings** page:
1. Go to **Settings → Riot Account**
2. Enter your **Riot ID** (format: `GameName#TAG`)
3. Click **Save**
4. On your Profile page, click **Update Stats** to fetch latest data from Riot API

> Stats are cached in the database — no API call on every profile load.

---

## Security

- API key is read from `IConfiguration` — never hardcoded
- `appsettings.Development.json` is gitignored
- Uploads stored in `wwwroot/uploads/` (also gitignored)

---

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- SQL Server (or SQL Server Express)
- [EF Core Tools](https://learn.microsoft.com/en-us/ef/core/cli/dotnet): `dotnet tool install --global dotnet-ef`
