# Project Plan: Dashboard UI Fix

## Overview
The esports dashboard UI in `Views/Home/Index.cshtml` needs to be enhanced to display denser data without simplifying or changing the overall layout/theme. This includes restoring multiple match history entries, scrim availability listings, and team momentum events, along with improving the Team Readiness card.

## Project Type
WEB

## Success Criteria
1. **Match History restored:** Shows at least 5 matches with opponent name, Win/Loss result, LP change, and timestamp.
2. **Scrim List restored:** Shows at least 3 scrim cards with team name, rank, winrate, record, streak, countdown/time, and slot status.
3. **Information density restored:** List displays are compact, keeping multiple items visible.
4. **Team Readiness Card enhanced:** Shows "5/5 Players online" and next scrim time with a clear status.
5. **Team Momentum enhanced:** Shows at least 3 events (Wins, Rank up, Tournament joins).
6. **Preserved UI:** Hero section, color theme, and layout remain exactly the same.

## Tech Stack
- **Frontend:** Razor Pages (HTML), TailwindCSS, DaisyUI (pre-existing)
- **Language:** C# / .NET Core (backend - though mock data is expected initially here)

## File Structure
- `Views/Home/Index.cshtml`

## Task Breakdown

### Task 1: Enhance Team Readiness Card
- **Agent:** `frontend-specialist`
- **Skills:** `frontend-design`
- **Priority:** P1
- **Dependencies:** None
- **INPUT:** Current Top Cards structure in `Index.cshtml`.
- **OUTPUT:** Updated Top Cards to prominently feature the "5/5 Players Online" text, along with the "Next scrim time" and status indicators.
- **VERIFY:** Display looks correct, dense without excessive scrolling.

### Task 2: Restore Scrim List Data
- **Agent:** `frontend-specialist`
- **Skills:** `frontend-design`
- **Priority:** P1
- **Dependencies:** None
- **INPUT:** Hardcoded `view-0` Scrim Panel with 1 entry.
- **OUTPUT:** Expanded `view-0` panel containing at least 3 entries/cards. Each card has Team Name, Rank, Winrate, Record, and Streak info.
- **VERIFY:** 3 vertically aligned cards display inside the left column, using compact padding.

### Task 3: Restore Match History Data
- **Agent:** `frontend-specialist`
- **Skills:** `frontend-design`
- **Priority:** P2
- **Dependencies:** None
- **INPUT:** Hardcoded table under "Match History" containing 1 single `<tr>`.
- **OUTPUT:** 5 distinct `<tr>` entries representing different previous matches to fill out the table visually.
- **VERIFY:** 5 rows render cleanly with correct Win/Loss colors and LP indicators.

### Task 4: Expand Team Momentum
- **Agent:** `frontend-specialist`
- **Skills:** `frontend-design`
- **Priority:** P2
- **Dependencies:** None
- **INPUT:** Activity feed section in the right column with 1 event.
- **OUTPUT:** 3 distinct timeline nodes showing varied activity (Win, Promoted, Tournament Join).
- **VERIFY:** Clean feed UI displaying all 3 events sequentially with appropriate icons.

## Phase X: Verification
- [ ] No purple/violet hex codes injected.
- [ ] No design simplifications or sections removed.
- [ ] Run `python .agent/skills/frontend-design/scripts/ux_audit.py .` (if applicable)
- [ ] Manual visual verification via `npm run dev` or `dotnet run` browser check.
