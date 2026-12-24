# Riding Crop

Seven craftable one-handed riding crops, from plain leather to the finest of the family. Every hit deals blunt damage **and makes the target bleed**. They swing like the Club, have no secondary attack, make their own swing and slap sounds, and train their own skill, **RidingCrop**.

## The crops

| # | Item | Station | Ingredients | Blunt | Bleed per second | Durability |
|---|---|---|---|--:|--:|--:|
| 1 | Do I boar you? | Workbench 1 | 10 Leather Scraps, 2 Resin, 5 Wood | 20 | 10 | 200 |
| 2 | Dear, oh deer! | Workbench 2 | 10 Deer Hide, 2 Bronze, 5 Fine Wood | 28 | 12.5 | 250 |
| 3 | Bear with me! | Forge 1 | 10 Bear Hide, 2 Surtling Core, 5 Core Wood | 39.2 | 15.6 | 300 |
| 4 | Howl yeah! | Forge 2 | 10 Wolf Pelt, 2 Obsidian, 5 Fine Wood | 54.9 | 19.5 | 350 |
| 5 | Loxy Poxy | Forge 3 | 10 Lox Pelt, 2 Tar, 5 Ancient Bark | 76.8 | 24.4 | 400 |
| 6 | Askvin worthy | Black Forge 1 | 10 Askvin Hide, 2 Charred Bone, 5 Ashwood | 107.6 | 30.5 | 450 |
| 7 | Seal the deal! | Black Forge 2 | 10 Moose Hide, 2 Seal Pelt, 5 Timberwood | 150.6 | 38.1 | 500 |

- Values are for quality 1 at skill 0. The last hit of a combo deals double damage.
- **Upgrades:** up to quality 4. Each one adds 6 blunt damage and 40 durability, costs half of the recipe and needs one station level more.
- **Bleeding:** once a second for 5 seconds; armour and resistances do not reduce it. A creature has one bleeding at a time, also when a weapon of another KydlDev mod hits it.

Stagger, block and more numbers are in the FAQ on the mod page.

## Settings
Press **F6** and pick Riding Crop, or edit `BepInEx/config/com.kydldev.RidingCrop.cfg`.

| Setting | Default | What it does |
|---|---|---|
| Enable Mod, Enable Crops, Enable Sound | true | The whole mod, the crops with their skill, the own sounds |
| WhooshVolume, SlapVolume | 1 | Volume of the swing and of the hit (0 to 1) |
| ReplaceVanillaSounds | true | Off: the Club's sounds play as well |
| SlapNormalize | true | Cuts the quiet start of the hit sound, so you hear it the moment you hit |
| Recipe of each crop | see the table | Station, station level, amount and ingredients (admin only) |
| DebugLog / Enable | false | Detailed log lines for bug reports |

The Enable and Sound settings need a game restart. Keep the mod on in worlds and for characters that use the crops: while it is off, the game does not know these items.

The FAQ on the mod page explains every setting and answers the how-to and troubleshooting questions.

## Multiplayer
Every player and the server need the mod and KydlCore, in exactly the same version. The sound settings are your own.

---

![KydlDev](https://raw.githubusercontent.com/kydlDev/.github/main/branding/KydlDev-banner-960x240.png)

## Get help and stay in touch
Questions, bug reports, ideas or mod requests? Come say hi in the **KydlDev Discord**: **https://discord.gg/tX2CcTNC4W**
Everyone is welcome, and it is the quickest way to reach me. Source code and issues: https://github.com/kydlDev
