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

The full changelog (1 entry) is in the [`changelog/`](changelog/) folder, 10 per file (higher number = newer, latest: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). Per-release summaries: [Releases](../../releases).

# ReachExtender (fork)

> **Original author · Original source**
> **Mattdokn** — https://hub.sp-tarkov.com/files/file/1758-reach-extender/
>
> This repository is a **fork** of the original above. Features are unchanged; it is only **ported to build and run on SPT 4.1**.

Extends loot/door interaction range. Sphere casting allows slightly off-center aiming to pick up items, including items below floors within the configured distance.

Current baseline: **SPT 4.1**.

![Sphere casting](Reach%20Extender%20Sphere%20Casting.gif)

---

## Changes for the 4.1 port

**One type name:** `EFTPhysicsClass` → `PhysicsExtensions` (3 locations).

Cross-checked against two independent sources:

| Source | Result |
|---|---|
| SPT 4.1 wiki `Class_Name_Mappings.md` | `` `EFTPhysicsClass` `` → `` `PhysicsExtensions` `` |
| assembly-tool `GClass-Mappings.json5` | Same type, `NewName: "PhysicsExtensions"` |

Both tables match line by line down to nested types (`Class421`, `SyncTransformsClass`, `GClass745`, etc.), confirming they refer to the same type. Its namespace remains global.

The rest (`EFTHardSettings`, `GameWorld`, `FindInteractable`, `InteractiveLootMaskWPlayer`, `LootMaskObstruction`, `LOOT_RAYCAST_DISTANCE`, etc.) were already real names and are absent from the rename table, so they remain unchanged.

### Evidence that this is the only rename

The repository included a 4.0 `Assembly-CSharp.dll`, allowing actual compilation against it:

| | Result |
|---|---|
| Original source × 4.0 assembly | **Build passed** |
| Renamed source × 4.0 assembly | **Only one error**: `error CS0103: The name 'PhysicsExtensions' does not exist` |

This is the only name that breaks against 4.0; the rest of the code remains valid for both 4.0 and 4.1.

---

## Build settings were also reworked

- Old csproj → SDK style; `net471` → `netstandard2.1`.
- **Removed the bundled `References/` folder (14MB).** Its 4.0 DLLs produce plugins targeting types absent in 4.1. The 4.0 `Assembly-CSharp` resolves every name in this project without complaint, making the incorrect result **silent**. References now come from the actual installation.
- Removed `Properties/AssemblyInfo.cs`, moving values into the csproj.
- The release ZIP is now written **outside** its input folder. Writing inside makes it read the file it is creating, causing a “used by another process” error.

## Building

```
dotnet build ReachExtender.sln
```

Paths come from `SptRoot`, defaulting to `E:\SPT 4.1`. Override through `-p:SptRoot=...` or an environment variable of the same name. Incorrect paths give an explanatory error:

```
error : SptRoot 'D:\wrong' does not look like an SPT install
        (missing EscapeFromTarkov_Data\Managed\Assembly-CSharp.dll).
```

Builds copy directly to `$(SptRoot)\BepInEx\plugins\` and also create `Release\ReachExtender.zip`.

## Settings (BepInEx Configuration Manager, F12)

| Setting | Default |
|---|---|
| Loot/Container Interaction Distance | 2.0 (game default 1.3) |
| Door Interaction Distance | 1.0 |
| How far to reach below floors to loot | 0.75 (0 = off) |
| Sphere Cast Radius | 0.1 (0 = off) |
| Show debug sphere | Off |
