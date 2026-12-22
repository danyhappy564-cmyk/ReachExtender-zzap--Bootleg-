<p align="center">
  <a href="README.md"><img alt="한국어" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%95%9C%EA%B5%AD%EC%96%B4%EB%A1%9C%20%EB%B3%B4%EA%B8%B0-6e7681?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English (this page)" src="https://img.shields.io/badge/English-This%20page-1f6feb?style=for-the-badge"></a>
</p>

### ⚠️ IMPORTANT NOTICE / DISCLAIMER

- **Original Author:** Mattdokn
- **Original Repository:** Reach Extender
- **Original Link:** https://hub.sp-tarkov.com/files/file/1758-reach-extender/
- **License:** MIT
- **This Port By:** R_F (danyhappy564-cmyk) — unofficial, AI-assisted port. Not affiliated with or endorsed by the original author.

1. **Reflection & Take-Downs:** I deeply reflect on the ECOT incident. As an AI-assisted "vibe coder," I will immediately delete files if the original authors ask.
2. **No Re-Distribution:** These ported builds are unverified, temporary fixes. Please do NOT re-upload or share them anywhere else.
3. **Do Not Pester Original Authors:** Never report bugs or pester original modders regarding issues from my unofficial ports.
4. **Full Credit & Respect:** I will always credit original creators on GitHub and prioritize their decisions above all else.
5. **Support Original Creators:** Instead of using my ports, please visit the original authors' Forge pages to leave kind words or tips.

---

## Changelog

The full changelog (2 entries) is in the [`changelog/`](changelog/) folder, 10 per file (higher number = newer, latest: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). Per-release summaries: [Releases](../../releases).

# ReachExtender

A client mod that extends the interaction range for loot and doors. Slightly off-center aim still picks items up, and items sunk below the floor can be reached within the configured depth.

Current baseline: **SPT 5.0**.

On SPT 4.1, use the [previous release (4.1)](https://github.com/danyhappy564-cmyk/ReachExtender-zzap--Bootleg-/releases/tag/4.1). Its source is on the [`4.1` branch](https://github.com/danyhappy564-cmyk/ReachExtender-zzap--Bootleg-/tree/refs/heads/4.1).

> **Original author · Original source**
> **Mattdokn** — https://hub.sp-tarkov.com/files/file/1758-reach-extender/
>
> This repository is a **fork** of the original above, with the same features.

![Sphere casting](Reach%20Extender%20Sphere%20Casting.gif)

## Settings (F12)

| Setting | Default | Range | Meaning |
|---|---|---|---|
| Loot/Container Interaction Distance | 2.0 | 0–20 | Reach for items and containers (game default 1.3) |
| Door Interaction Distance | 1.0 | 0–5 | Reach for doors |
| How far to reach below floors to loot | 0.75 | 0–5 | Depth for items below the floor (0 = off) |
| Sphere Cast Radius | 0.1 | 0–2 | How far off-center your aim may be (0 = off) |
| Show debug sphere | Off | | Draws that radius as a sphere on screen |

Changes apply immediately, even during a raid.

## Installation

Extract `ReachExtender-2.0.0.zip` from the release into your SPT folder.

| File | Location |
|---|---|
| `ReachExtender.dll` | `BepInEx/plugins/` |

## Build

```
dotnet build ReachExtender/ReachExtender.csproj -c Release
```

This creates `release/ReachExtender-<version>.zip`. No game installation is needed to build.
