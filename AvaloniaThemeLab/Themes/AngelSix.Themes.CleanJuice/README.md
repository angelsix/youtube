# AngelSix.Themes.CleanJuice

A hardware-tech cyber-energy Avalonia 12 theme inspired by Luke's RetroSix CleanJuice brand and the CleanJuice AA charging web app, derived cleanly from `AngelSix.Themes.Default` and `AngelSix.ThemeEngine`.

## What it customises

- **Palette & polarity**: Deep cyber-navy dark surfaces (`#0C101B` / `#131A2C`) and cool lab-white light surfaces (`#F2F6FA`), paired with CleanJuice's signature electric cyan (`#17D8D6`), nominal emerald (`#2BD97C`), fast-charge pink (`#F25287`), and Ultra amber-gold (`#F0BE2E`) OKLCH ramps.
- **Typography & geometry**: Geometric display headings (`Orbitron` / `Avenir Next Condensed`), crisp sans-serif body (`Space Grotesk` / `Avenir Next`), hardware-tech corner radius (`BaseSize * 1.1`), energy-glow panel shadows, and discreet auto-hiding scrollbars.
- **Charging `ProgressBar`**: Framed energy track with accent border and luminous glow on the active fill.
- **Visual layer (`CleanJuiceBackdrop`)**: Reusable underlay drawing a faint engineering grid, a receding retro perspective cyber-grid floor, and subtle animated theme-colored lightning arcs — respecting `IsVisible` and `TimeProvider`.
- **Reusable widgets & icons**: `CleanJuiceIcons` (`LightningBolt`, `BatteryCell`, `Thermometer`, `UsbPlug`, `TelemetryPulse`, `HealthShield`), `CleanJuiceGlow` attached glow effect, `GlowingIcon`, `TierPill` (`Core` / `Pro` / `Ultra`), `BatteryCellCard`, and `TelemetryCard`.
