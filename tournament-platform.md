# CLASHCORE — LoL Amateur Tournament Platform

## Overview

Build a full-featured LoL Amateur Tournament Platform as an ASP.NET Core MVC web application with role-based access control, tournament management, single-elimination bracket generation with BYE support, match result entry, and MMR-based leaderboard.

**Project Type:** WEB (ASP.NET Core MVC)
**Reference Design:** FACEIT.com — Dark esports aesthetic

---

## User Review Required

> [!IMPORTANT]
> **Decisions Confirmed by User:**
> 1. **Auth:** ASP.NET Identity (built-in password hashing + roles)
> 2. **Bracket BYE:** Add BYE slots to fill 2^n, auto-win for BYE matches, no score input for BYE matches
> 3. **Admin Seed:** `admin@system.com` / `Admin123!` / Role: Admin (no admin registration)
> 4. **Tournament Lock:** After bracket generation → LOCK tournament (no add/remove teams, no new registrations)

> [!WARNING]
> **Database Connection:**
> - Server: `LAPTOP-PN16MELH`
> - Database: `clashcore`
> - Using Windows Authentication (Trusted Connection)

---

## Success Criteria

| # | Criterion | Verification |
|---|-----------|-------------|
| 1 | App builds and runs with `dotnet run` | ✅ No build errors |
| 2 | Admin can login with seed credentials | ✅ Login with admin@system.com |
| 3 | Admin can create tournament | ✅ Tournament appears in list |
| 4 | Captain can create team + add players | ✅ Team with members visible |
| 5 | Captain can register team to tournament | ✅ Registration shows as Pending |
| 6 | Admin approves team registration | ✅ Status changes to Approved |
| 7 | Admin generates bracket (with BYE support) | ✅ Bracket visible, tournament locked |
| 8 | Organizer enters match results | ✅ Winner advances to next match |
| 9 | MMR updates correctly | ✅ +25 win, -15 lose |
| 10 | Leaderboard shows top players by MMR | ✅ Sorted descending |

---

## Tech Stack

| Component | Technology | Rationale |
|-----------|-----------|-----------|
| Framework | ASP.NET Core MVC (.NET 8) | User requirement, enterprise-grade |
| ORM | Entity Framework Core 8 | First-class .NET support |
| Database | SQL Server (Local) | User requirement |
| Auth | ASP.NET Identity | Built-in roles, password hashing, claims |
| CSS Framework | TailwindCSS 3 + DaisyUI 4 | User requirement, rapid UI |
| View Engine | Razor Views (.cshtml) | MVC standard |
| Build Tool | Node.js (npm) for TailwindCSS | TailwindCSS build pipeline |

### NuGet Packages

```xml
<PackageReference Include="Microsoft.AspNetCore.Identity.EntityFrameworkCore" Version="8.0.*" />
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.0.*" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="8.0.*" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="8.0.*" />
```

### npm Packages

```json
{
  "tailwindcss": "^3.4",
  "daisyui": "^4.x",
  "@tailwindcss/typography": "^0.5"
}
```

---

## File Structure

```
Clashcore/
├── Controllers/
│   ├── HomeController.cs
│   ├── AccountController.cs
│   ├── TournamentController.cs
│   ├── TeamController.cs
│   ├── MatchController.cs
│   └── LeaderboardController.cs
├── Data/
│   ├── ApplicationDbContext.cs
│   └── SeedData.cs
├── Models/
│   ├── ApplicationUser.cs          (extends IdentityUser)
│   ├── PlayerProfile.cs
│   ├── Team.cs
│   ├── TeamMember.cs
│   ├── Tournament.cs
│   ├── TournamentRegistration.cs
│   ├── Match.cs
│   └── MatchParticipant.cs
├── Services/
│   ├── ITournamentService.cs
│   ├── TournamentService.cs
│   ├── IBracketService.cs
│   ├── BracketService.cs
│   ├── IMatchService.cs
│   └── MatchService.cs
├── ViewModels/
│   ├── Account/
│   │   ├── LoginViewModel.cs
│   │   └── RegisterViewModel.cs
│   ├── Tournament/
│   │   ├── CreateTournamentViewModel.cs
│   │   └── TournamentDetailViewModel.cs
│   ├── Team/
│   │   ├── CreateTeamViewModel.cs
│   │   └── TeamDetailViewModel.cs
│   ├── Match/
│   │   └── EnterResultViewModel.cs
│   └── BracketViewModel.cs
├── Views/
│   ├── Shared/
│   │   ├── _Layout.cshtml
│   │   ├── _LoginPartial.cshtml
│   │   ├── _ValidationScriptsPartial.cshtml
│   │   └── _ViewImports.cshtml
│   ├── Home/
│   │   └── Index.cshtml
│   ├── Account/
│   │   ├── Login.cshtml
│   │   └── Register.cshtml
│   ├── Tournament/
│   │   ├── Index.cshtml
│   │   ├── Details.cshtml
│   │   ├── Create.cshtml
│   │   └── Bracket.cshtml
│   ├── Team/
│   │   ├── Index.cshtml
│   │   ├── Create.cshtml
│   │   └── Details.cshtml
│   ├── Match/
│   │   └── EnterResult.cshtml
│   └── Leaderboard/
│       └── Index.cshtml
├── wwwroot/
│   ├── css/
│   │   └── site.css              (TailwindCSS output)
│   └── js/
│       └── site.js
├── Styles/
│   └── input.css                 (TailwindCSS source with @tailwind directives)
├── Program.cs
├── appsettings.json
├── tailwind.config.js
├── package.json
└── Clashcore.csproj
```

---

## Task Breakdown

### Phase 0: Project Foundation

#### Task 0.1 — Convert to MVC + Install NuGet Packages
- **Agent:** `backend-specialist`
- **INPUT:** Existing API-only .csproj
- **OUTPUT:** Updated .csproj with MVC + Identity + EF Core packages
- **VERIFY:** `dotnet restore` succeeds

#### Task 0.2 — Setup TailwindCSS + DaisyUI Pipeline
- **Agent:** `frontend-specialist`
- **INPUT:** Empty wwwroot
- **OUTPUT:** package.json, tailwind.config.js, input.css, build script
- **VERIFY:** `npm run build:css` generates wwwroot/css/site.css

#### Task 0.3 — Configure Program.cs
- **Agent:** `backend-specialist`
- **INPUT:** Existing API-only Program.cs
- **OUTPUT:** Full MVC configuration with Identity, EF Core, Authorization policies, cookie auth
- **VERIFY:** `dotnet build` succeeds

#### Task 0.4 — Configure Connection String
- **Agent:** `backend-specialist`
- **INPUT:** Server LAPTOP-PN16MELH, DB clashcore
- **OUTPUT:** Updated appsettings.json with connection string
- **VERIFY:** Connection string is valid format

---

### Phase 1: Data Layer

#### Task 1.1 — Create Entity Models
- **Agent:** `backend-specialist`
- **INPUT:** Entity spec from user
- **OUTPUT:** All 8 model classes in Models/
- **VERIFY:** All required properties and relationships present

**Models:**

| Model | Key Properties |
|-------|---------------|
| `ApplicationUser` | Extends IdentityUser, adds DisplayName |
| `PlayerProfile` | UserId (FK), MMR (default 1000) |
| `Team` | Id, Name, Tag, CaptainId (FK) |
| `TeamMember` | TeamId (FK), PlayerId (FK), JoinedAt |
| `Tournament` | Id, Name, Description, Status (enum), MaxTeams, CreatedById, IsLocked |
| `TournamentRegistration` | TeamId, TournamentId, Status (enum), RegisteredAt |
| `Match` | Id, TournamentId, Round, MatchOrder, NextMatchId (self-ref), IsBye |
| `MatchParticipant` | MatchId, TeamId, Score, IsWinner |

**Enums:**
```csharp
enum TournamentStatus { Draft, OpenForRegistration, BracketGenerated, InProgress, Completed }
enum RegistrationStatus { Pending, Approved, Rejected }
```

#### Task 1.2 — Create DbContext with Fluent API
- **Agent:** `backend-specialist`
- **INPUT:** All models
- **OUTPUT:** ApplicationDbContext.cs with full Fluent API configuration
- **VERIFY:** All relationships properly configured

**Key Fluent API configs:**
- `Match.NextMatch` → Self-referencing FK
- `Team.Captain` → FK to ApplicationUser
- `TeamMember` → Composite key (TeamId, PlayerId)
- `MatchParticipant` → Composite key (MatchId, TeamId)
- `TournamentRegistration` → Composite key (TeamId, TournamentId)
- Cascade delete restrictions where appropriate

#### Task 1.3 — Create Seed Data
- **Agent:** `backend-specialist`
- **INPUT:** Admin credentials (admin@system.com / Admin123!)
- **OUTPUT:** SeedData.cs that creates Admin user + roles on startup
- **VERIFY:** Admin can login after first migration

**Seed Logic:**
1. Create roles: Admin, Organizer, Captain, Player
2. Create admin user with email admin@system.com
3. Assign Admin role
4. Create PlayerProfile with default MMR 1000

#### Task 1.4 — Run Initial Migration
- **Agent:** `backend-specialist`
- **INPUT:** DbContext ready
- **OUTPUT:** Migration files + database created
- **VERIFY:** `dotnet ef database update` succeeds, tables exist

---

### Phase 2: Service Layer

#### Task 2.1 — Tournament Service
- **Agent:** `backend-specialist`
- **INPUT:** Tournament model
- **OUTPUT:** ITournamentService + TournamentService

**Methods:**
```csharp
Task<Tournament> CreateAsync(string name, string description, int maxTeams, string createdById)
Task<List<Tournament>> GetAllAsync()
Task<Tournament?> GetByIdAsync(int id)
Task<bool> OpenRegistrationAsync(int tournamentId)
Task<bool> LockTournamentAsync(int tournamentId)  // After bracket gen
Task<bool> UpdateStatusAsync(int id, TournamentStatus status)
```

#### Task 2.2 — Bracket Service (CRITICAL)
- **Agent:** `backend-specialist`
- **INPUT:** List of approved teams
- **OUTPUT:** IBracketService + BracketService

**Algorithm:**
```
1. Get approved teams for tournament
2. Shuffle teams randomly
3. Calculate next power of 2 (e.g., 5 teams → 8 slots)
4. Fill remaining slots with BYE
5. Create Round 1 matches (pair teams: 1v2, 3v4, ...)
6. For BYE matches: auto-set winner, mark IsBye=true
7. Create subsequent round matches (empty, linked via NextMatchId)
8. Lock tournament (IsLocked = true)
```

**Key Rules:**
- BYE matches: no score entry, auto-advance winner
- After generation: tournament is LOCKED
- Single Elimination only

#### Task 2.3 — Match Service
- **Agent:** `backend-specialist`
- **INPUT:** Match, MatchParticipant models
- **OUTPUT:** IMatchService + MatchService

**Methods:**
```csharp
Task<bool> EnterResultAsync(int matchId, int winnerTeamId, int winnerScore, int loserScore)
// Inside EnterResult:
//   1. Set IsWinner on participants
//   2. Set scores
//   3. Move winner to NextMatch (create MatchParticipant for next match)
//   4. Update MMR: winning team players +25, losing team players -15
//   5. Check if tournament is complete (final match has winner)
```

---

### Phase 3: Authentication & Authorization

#### Task 3.1 — Account Controller
- **Agent:** `backend-specialist`
- **INPUT:** Identity setup
- **OUTPUT:** AccountController with Login, Register, Logout actions

**Rules:**
- Register: Only creates Player role by default
- Register: Auto-creates PlayerProfile with MMR 1000
- No admin registration (seeded only)
- Organizer/Captain roles assigned by Admin

#### Task 3.2 — Role Management
- **Agent:** `backend-specialist`
- **INPUT:** 4 roles
- **OUTPUT:** Admin panel to assign roles to users

**Authorization Matrix:**

| Action | Admin | Organizer | Captain | Player |
|--------|-------|-----------|---------|--------|
| Create Tournament | ✅ | ❌ | ❌ | ❌ |
| Generate Bracket | ✅ | ❌ | ❌ | ❌ |
| Approve Registration | ✅ | ✅ | ❌ | ❌ |
| Manage Matches | ✅ | ✅ | ❌ | ❌ |
| Enter Match Results | ✅ | ✅ | ❌ | ❌ |
| Create Team | ❌ | ❌ | ✅ | ❌ |
| Register Team | ❌ | ❌ | ✅ | ❌ |
| View Only | ✅ | ✅ | ✅ | ✅ |

---

### Phase 4: Controllers

#### Task 4.1 — HomeController
- **Agent:** `frontend-specialist`
- **INPUT:** Design system
- **OUTPUT:** Landing page with tournament highlights, recent matches, top players

#### Task 4.2 — TournamentController
- **Agent:** `backend-specialist`
- **INPUT:** TournamentService, BracketService
- **OUTPUT:** Full CRUD + bracket generation + registration management

**Actions:**
- `Index` — List all tournaments
- `Details(int id)` — Tournament detail with registered teams
- `Create` — [Admin] Create tournament form
- `OpenRegistration(int id)` — [Admin] Open for registration
- `ApproveTeam(int tournamentId, int teamId)` — [Admin/Organizer] Approve registration
- `GenerateBracket(int id)` — [Admin] Generate bracket + lock tournament
- `Bracket(int id)` — View bracket (all users)

#### Task 4.3 — TeamController
- **Agent:** `backend-specialist`
- **INPUT:** Team models
- **OUTPUT:** Team CRUD + member management + tournament registration

**Actions:**
- `Index` — List teams (or my teams for Captain)
- `Create` — [Captain] Create team
- `Details(int id)` — Team detail with members
- `AddMember` — [Captain] Add player to team
- `Register(int tournamentId)` — [Captain] Register team to tournament

#### Task 4.4 — MatchController
- **Agent:** `backend-specialist`
- **INPUT:** MatchService
- **OUTPUT:** Match result entry

**Actions:**
- `EnterResult(int matchId)` — [Admin/Organizer] Enter score, select winner
- No result entry for BYE matches

#### Task 4.5 — LeaderboardController
- **Agent:** `backend-specialist`
- **INPUT:** PlayerProfile data
- **OUTPUT:** Top players sorted by MMR descending

---

### Phase 5: Views (UI/UX)

#### Task 5.1 — Layout & Navigation
- **Agent:** `frontend-specialist`
- **Design System:** [MASTER.md](file:///c:/taro/workspace/visual%20studio/Clashcore/Clashcore/design-system/clashcore/MASTER.md)
- **OUTPUT:** _Layout.cshtml with:
  - Dark esports navbar (CLASHCORE logo, nav links)
  - Role-based nav items (Admin sees management links)
  - Footer with branding
  - DaisyUI dark theme applied

#### Task 5.2 — Home Page
- **Agent:** `frontend-specialist`
- **OUTPUT:** Hero section with call-to-action, live tournament cards, quick leaderboard preview

#### Task 5.3 — Auth Pages (Login/Register)
- **OUTPUT:** DaisyUI form components, dark theme, validation display

#### Task 5.4 — Tournament Pages
- **OUTPUT:**
  - Tournament list: Card grid with status badges
  - Tournament detail: Info + registered teams + approve buttons
  - Create: DaisyUI form
  - Bracket: Visual bracket using CSS grid/flex

#### Task 5.5 — Bracket Visualization (HIGHLIGHT)
- **Agent:** `frontend-specialist`
- **OUTPUT:** Visual single-elimination bracket using CSS grid
- **Design:** Connected bracket lines, team names, scores, BYE indicators
- **Ref:** Classic tournament bracket layout with rounds flowing left-to-right

#### Task 5.6 — Team Pages
- **OUTPUT:** Team card list, team detail with member roster, create form

#### Task 5.7 — Match Result Entry
- **OUTPUT:** DaisyUI form with team selectors, score inputs, winner selection

#### Task 5.8 — Leaderboard Page
- **OUTPUT:** DaisyUI table with rank, player name, MMR, win/loss indicator

---

### Phase 6: Integration & Polish

#### Task 6.1 — Wire Up All Services in DI
- Register all services in Program.cs

#### Task 6.2 — Add ViewImports & ViewStart
- Configure tag helpers, namespaces

#### Task 6.3 — Error Handling & Validation
- Model validation with DataAnnotations
- Custom error pages
- TempData flash messages for user feedback

---

### Phase 7: Verification

#### Task 7.1 — Build Verification
```bash
dotnet build
```

#### Task 7.2 — Database Migration
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

#### Task 7.3 — Runtime Test
```bash
dotnet run
```
- Login as admin@system.com / Admin123!
- Create tournament
- Register as Captain → Create team → Register to tournament
- Approve registration
- Generate bracket
- Enter match results
- Check leaderboard

---

## Architecture Diagram

```mermaid
graph TD
    A["Browser (Razor Views + TailwindCSS + DaisyUI)"] --> B["ASP.NET Core MVC Controllers"]
    B --> C["Service Layer"]
    C --> D["EF Core DbContext"]
    D --> E["SQL Server (clashcore)"]
    B --> F["ASP.NET Identity"]
    F --> D

    subgraph "Controllers"
        B1["HomeController"]
        B2["AccountController"]
        B3["TournamentController"]
        B4["TeamController"]
        B5["MatchController"]
        B6["LeaderboardController"]
    end

    subgraph "Services"
        C1["TournamentService"]
        C2["BracketService"]
        C3["MatchService"]
    end

    B --> B1 & B2 & B3 & B4 & B5 & B6
    C --> C1 & C2 & C3
```

## Data Flow: Bracket Generation

```mermaid
sequenceDiagram
    participant Admin
    participant Controller
    participant BracketService
    participant DB

    Admin->>Controller: GenerateBracket(tournamentId)
    Controller->>BracketService: GenerateAsync(tournamentId)
    BracketService->>DB: Get approved teams
    DB-->>BracketService: List of teams
    BracketService->>BracketService: Shuffle teams
    BracketService->>BracketService: Calculate 2^n slots
    BracketService->>BracketService: Add BYE teams
    BracketService->>BracketService: Create Round 1 matches
    BracketService->>BracketService: Auto-resolve BYE matches
    BracketService->>BracketService: Create subsequent rounds
    BracketService->>DB: Save all matches
    BracketService->>DB: Lock tournament (IsLocked=true)
    DB-->>Controller: Success
    Controller-->>Admin: Redirect to Bracket view
```

---

## Open Questions

None — all clarified by user. Ready for implementation.

---

## Verification Plan

### Automated Tests
- `dotnet build` — No compilation errors
- `dotnet ef database update` — Migration applies cleanly

### Manual Verification (Browser Test)
1. Navigate to app URL
2. Login as Admin (admin@system.com / Admin123!)
3. Create a tournament
4. Register a new Captain user → Create team → Register to tournament
5. Admin approves registration
6. Admin generates bracket (test with 3, 5, 7 teams for BYE)
7. Organizer enters match results
8. Verify MMR updates on leaderboard
9. Verify tournament is locked after bracket generation
