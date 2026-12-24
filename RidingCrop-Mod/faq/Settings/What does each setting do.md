What does each setting do?

Press **F6** to change them in the game. The names below are the ones in the config file.

**DebugLog**

| Setting | Default | What it does |
|---|---|---|
| Enable | false | Writes detailed lines to the BepInEx log (asset bundle contents, every crop's stats, recipes and stations, sound setup, every whoosh, slap and bleed event). Can be changed while the game runs. For troubleshooting only. |

**General**

| Setting | Default | What it does |
|---|---|---|
| Enable Mod | true | Switches the whole mod on or off. Needs a game restart: the items and the skill are added when the game starts. While it is off the Riding Crop items are unknown to the game, so keep it on for any world or character that uses them, and use the same value as the server. |
| Enable Crops | true | Adds the seven Riding Crops and their RidingCrop skill. Needs a game restart. Use the same value as the server. |
| Enable Sound | true | The crops use their own swing and hit sounds. Off keeps the Club's sounds. Needs a game restart. |

**Sound**

| Setting | Default | What it does |
|---|---|---|
| WhooshVolume | 1 | Volume of the swing (whoosh) sound. Needs a game restart (0 to 1). |
| SlapVolume | 1 | Volume of the slap sound when the crop hits something. Needs a game restart (0 to 1). |
| ReplaceVanillaSounds | true | On = the crops only make their own swing and hit sounds. Off = the Club's sounds play as well. Needs a game restart. |
| SlapNormalize | true | On = when the game starts, cut the quiet lead-in from the start of the slap sound so the impact is heard the moment you hit (the slap file has roughly 50-70 ms of build-up before the impact), and raise the sound to the loudest level its data allows. Off = use the sound exactly as it is in the asset bundle. Needs a game restart. |
