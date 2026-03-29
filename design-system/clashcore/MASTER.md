# Design System Master File — CLASHCORE

> **LOGIC:** When building a specific page, first check `design-system/pages/[page-name].md`.
> If that file exists, its rules **override** this Master file.
> If not, strictly follow the rules below.

---

**Project:** CLASHCORE — LoL Amateur Tournament Platform
**Generated:** 2026-03-29
**Category:** Esports / Gaming / Competitive
**Reference:** FACEIT.com dark esports aesthetic

---

## 🎨 Design Commitment: TACTICAL HUD

- **Topological Choice:** Asymmetric split with data-heavy sidebars, HUD-style overlays
- **Risk Factor:** Sharp military/tactical edges, aggressive neon accents on pitch-dark backgrounds
- **Readability Conflict:** High contrast neon-on-dark ensures readability while feeling intense
- **Cliché Liquidation:** No glassmorphism, no mesh gradients, no soft rounded SaaS layouts

---

## Global Rules

### Color Palette (FACEIT-Inspired Dark Esports)

| Role | Hex | CSS Variable | Usage |
|------|-----|--------------|-------|
| Primary (Orange) | `#FF5500` | `--color-primary` | Main brand, CTA buttons, active states |
| Secondary (Teal) | `#00D4AA` | `--color-secondary` | Success states, win indicators, positive |
| Danger (Red) | `#EF4444` | `--color-danger` | Errors, losses, destructive actions |
| Warning (Amber) | `#F59E0B` | `--color-warning` | Pending states, alerts |
| Background Dark | `#0D1117` | `--color-bg-dark` | Page background |
| Background Card | `#161B22` | `--color-bg-card` | Card surfaces, panels |
| Background Elevated | `#1C2333` | `--color-bg-elevated` | Hover states, active surfaces |
| Border | `#30363D` | `--color-border` | Borders, dividers |
| Text Primary | `#E6EDF3` | `--color-text` | Main text |
| Text Muted | `#8B949E` | `--color-text-muted` | Secondary text, labels |

**Color Notes:**
- 🚫 NO purple/violet/indigo anywhere (Purple Ban)
- Orange (#FF5500) is the hero color — aggressive, competitive, FACEIT-inspired
- Teal (#00D4AA) for wins/success — contrasts orange without clashing
- Deep dark backgrounds (#0D1117) — not pure black, slightly blue-tinted for depth

### Typography

- **Heading Font:** Russo One (bold, angular, esports identity)
- **Body Font:** Chakra Petch (technical, gaming, readable)
- **Mood:** competitive, tactical, bold, high-energy

**Google Fonts:**
```css
@import url('https://fonts.googleapis.com/css2?family=Chakra+Petch:wght@300;400;500;600;700&family=Russo+One&display=swap');
```

### Geometry

- **Border Radius:** 2px–4px (SHARP. No rounded-lg. This is competitive esports, not a lifestyle app)
- **Borders:** 1px solid #30363D — crisp, tactical
- **Cards:** Sharp edges, subtle glow on hover (orange/teal border glow)

### Spacing (8-point grid)

| Token | Value | Usage |
|-------|-------|-------|
| `--space-xs` | 4px | Tight gaps |
| `--space-sm` | 8px | Icon gaps |
| `--space-md` | 16px | Standard padding |
| `--space-lg` | 24px | Section padding |
| `--space-xl` | 32px | Large gaps |
| `--space-2xl` | 48px | Section margins |

### Shadow Depths

| Level | Value | Usage |
|-------|-------|-------|
| `--shadow-sm` | `0 1px 3px rgba(0,0,0,0.3)` | Subtle lift |
| `--shadow-md` | `0 4px 12px rgba(0,0,0,0.4)` | Cards |
| `--shadow-lg` | `0 8px 24px rgba(0,0,0,0.5)` | Modals |
| `--shadow-glow-primary` | `0 0 20px rgba(255,85,0,0.3)` | Orange glow |
| `--shadow-glow-secondary` | `0 0 20px rgba(0,212,170,0.3)` | Teal glow |

---

## DaisyUI Theme Configuration

```js
// tailwind.config.js
daisyui: {
  themes: [{
    clashcore: {
      "primary": "#FF5500",
      "secondary": "#00D4AA",
      "accent": "#F59E0B",
      "neutral": "#1C2333",
      "base-100": "#0D1117",
      "base-200": "#161B22",
      "base-300": "#1C2333",
      "info": "#3B82F6",
      "success": "#00D4AA",
      "warning": "#F59E0B",
      "error": "#EF4444",
    }
  }]
}
```

---

## Anti-Patterns (Do NOT Use)

- ❌ Purple/violet/indigo colors anywhere
- ❌ Glassmorphism (backdrop-blur + thin borders)
- ❌ Mesh/Aurora gradients
- ❌ Rounded corners > 8px (keep it SHARP)
- ❌ Emojis as icons — use SVG (Heroicons/Lucide)
- ❌ Missing cursor:pointer on interactive elements
- ❌ Layout-shifting hovers
- ❌ Instant state changes (always 150-300ms transitions)
- ❌ Generic SaaS split-screen hero layouts

---

## Pre-Delivery Checklist

- [ ] No purple/violet anywhere
- [ ] All icons are SVG (Heroicons/Lucide)
- [ ] `cursor-pointer` on all clickable elements
- [ ] Hover states with smooth transitions (150-300ms)
- [ ] Text contrast 4.5:1 minimum on dark bg
- [ ] Focus states visible for keyboard navigation
- [ ] Responsive: 375px, 768px, 1024px, 1440px
- [ ] No content behind fixed navbars
- [ ] No horizontal scroll on mobile
- [ ] Sharp geometry (2-4px border-radius)
