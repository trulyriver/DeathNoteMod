# Death Note Mod for Among Us

A Death Note themed role mod for Among Us (Steam, Windows), built on
[MiraAPI](https://github.com/All-Of-Us-Mods/MiraAPI) and [Reactor](https://github.com/NuclearPowered/Reactor).

| Role | Team | What it does |
|---|---|---|
| **Kira** | Replaces Impostor | No kill button. Opens the **Death Note**, picks a color and a name. If both belong to the same player, that player dies anywhere on the map. A wrong match still starts the cooldown. Everyone can see the notebook in Kira's hands while it's open. Keeps vents and sabotage. |
| **L** | Innocent | **Detect** once per round: stand next to a living player (not in a vent) and see their role, e.g. "John is Kira". Recharges after every meeting. |
| **Innocent** | Innocent | The renamed Crewmate. Does tasks. |

Custom hats: **Light Yagami Hair** and **L Lawliet Hair** (loaded by
[CorsacCosmetics](https://github.com/XtraCube/CorsacCosmetics), MIT licensed, bundled in the download).

## Getting the download (GitHub builds it for you)

1. Make a free account at github.com, then click **New repository**. Name it e.g. `death-note-mod`, set it to Public, and create it.
2. On the new repo page, click **uploading an existing file**. Drag in **everything inside this folder**
   (including the `.github` folder), then click **Commit changes**.
3. Open the **Actions** tab. A build called "Build Death Note Mod" starts automatically and takes about 2–4 minutes.
4. When it shows a green check, open the **Releases** section (right side of the repo page).
   `DeathNoteMod-Steam.zip` is the file you and your friends download.
5. Every time you change and re-upload files, a new release is built automatically.

If the build shows a red X, open it, click the failed step, copy the error text and send it to Claude to fix.

## Installing (players)

See `INSTALL.txt` (it's also inside the zip). Short version: copy your Among Us folder,
unzip the download into the copy, and run `Among Us.exe` from there. Everyone in the lobby needs the same version.

## When Among Us updates

Mods are tied to a game version. This one targets Among Us **2026.9.29** (MiraAPI 0.6.1, Reactor 2.5.0-ci.371,
BepInEx be.735). After a game update, bump the versions in `DeathNoteMod/DeathNoteMod.csproj` and `.github/package.sh`
to whatever MiraAPI's latest release uses.

## Project layout

```
DeathNoteMod/Roles/          KiraRole, LRole
DeathNoteMod/Buttons/        DeathNoteButton (Kira), DetectButton + LDetections (L)
DeathNoteMod/DeathNote/      Notebook state, on-screen notebook UI, notebook held in Kira's hands (synced to everyone)
DeathNoteMod/Patches/        Crewmate -> Innocent rename, per-frame/per-game hooks
DeathNoteMod/Resources/      Button art, notebook art, role text (Locale/en_US.xml)
Cosmetics/Hats/              Hat PNGs + settings for CorsacCosmetics
.github/                     Automatic build + packaging
```

*Fan-made. Not affiliated with Innersloth or the Death Note creators.*
