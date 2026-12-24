# Changelog

## 2.0.4

### New
- **Your own recipes:** station, station level, amount and ingredients of every crop are settings. Only the server's admin can change them; the other players get the server's values.
- **Play it in your language:** every text, the settings page included, can be translated. Copy `config/RidingCrop/translation/English.json` to `German.json`, `French.json` and so on and translate the right-hand side of each line.

### Changed
- Needs KydlCore 1.3.0 or newer. It now does the start-up, the F6 page and the settings for every KydlDev mod; nothing changes while you play.
- A creature has one bleeding at a time, also when a weapon of another KydlDev mod (WhipItUp) hits it.
- Less work whenever the game creates an effect.
- README: shorter, one table with every crop. The block and stagger values moved to the FAQ.

### Testing
- Unit tests: 36 (1 of them check a rule with random values, FsCheck)
- Integration tests: 67
- Coverage of the testable code: 100%. Mutation testing (Stryker): 98.7% of the changes to the code are noticed by the tests, in every file at least 85%
- Benchmarks: 4, all inside their time limits
- TestLab tests: 13 in the suite, run 3 times in a row in the game on this build, all passed
- Visual tests: 2 (the F6 pages and the crop icons)

## 2.0.3

### Changed
- Needs KydlCore 1.2.1 or newer (it checks that no item shows a bare name or a wrong or shared icon).

### Fixed
- The seven crops had near-identical inventory icons. The icons are now made in Unity, one per crop colour (the crop upright, tilted to the right), packed in the mod's asset bundle and loaded from it. Nothing is rendered while the game runs any more.

### Testing
- The icon test also checks that every crop has a real name and description (no `[key]`) and an icon of its own, and that the test run logged no errors.
- Unit tests: 61 passed.
- Integration tests: 48 passed.
- Coverage of the testable code: 100%. Mutation testing (Stryker): 99.3% of the mutants are caught by the tests.
- Static analysis (SonarQube): no Medium or High issues.
- TestLab tests (in game with DrakesTestLab): the full suite of 10 tests per run, run 3 times in a row on the release build, all green (the release requirement).
- Visual tests: 1 (screenshots of icons and views, looked at in the test run).

## 2.0.2

### Changed
- The BepInExPack dependency is now 5.4.2360 (the latest on Hexium), the same as KydlCore.
- Needs KydlCore 1.2.0 or newer (the crops, the skill, the bleed effect, the icons and the network check now come from KydlCore).
- Debug log (`[DebugLog] Enable`): much more detailed. Every step says what it did and with which values, every early stop says why, and frequent lines are throttled so the log stays readable.

### Docs
- The FAQ has 14 questions (crafting, stations, upgrades, strength, skill, sounds, settings, troubleshooting); the README lists only BepInEx and KydlCore as requirements.

### Testing
- Unit tests: 61 passed.
- Integration tests: 48 passed.
- Coverage of the testable code: 100%. Mutation testing (Stryker): 99.3% of the mutants are caught by the tests.
- Performance benchmarks (BenchmarkDotNet): 8.
- Static analysis (SonarQube): no Medium or High issues.
- TestLab tests (in game with DrakesTestLab): the full suite of 10 tests per run, run 3 times in a row on the release build, all green (the release requirement).
- Visual tests: 1 (screenshots of icons and views, looked at in the test run).

## 2.0.1

- Changed: needs KydlCore 1.1.1 or newer (the KY hub shows every settings category of the mod as its own tab).
- Changed: all the **Enable** switches are now together in `[General]` and have new names: `Enable Mod` (was `EnableAll`) and `Enable Crops`, `Enable Sound` (each was `Enable` in its own section). The values you had set are taken over; the old entries are removed from your config file.
- Changed: `Enable Mod` is now the first setting of `[General]`, in the F1 menu and in the F6 hub (your value is taken over).

### Testing
- Unit tests: 61 passed. Integration tests: 38 passed.
- Property-based tests (FsCheck, included in the unit tests above): 6 property checks with generated inputs.
- Coverage of the testable code: 100%. Mutation testing (Stryker): 100% of the mutants are caught by the tests.
- Performance benchmarks (BenchmarkDotNet): 8.
- Static analysis (SonarQube): no Medium or High issues.
- In game with DrakesTestLab: the full suite of 9 tests per run, run 3 times in a row on the release build, all green (the release requirement).

## 2.0.0
- Tested in game with the full TestLab suite (9 tests): 3 green runs in a row on 2026-11-05, plus the ecosystem run with all 12 KydlDev mods loaded together.
- Ported to the KydlDev layout (KydlCore feature switches, new source layout, TestLab suites). No gameplay change. Checked in game on 2026-11-04 (clean start and quit with all mods loaded, no errors from this mod).
- Network check is now `EveryoneMustHaveMod` with exact version match (Patch level; it was Minor).
- Breaking: RidingCrop now needs the KydlCore mod (hard dependency). Install KydlCore as well.
- The settings are a tab in the KY hub window of KydlCore (F6).
- Config changes: `[General] Enabled` is now `[General] EnableAll` and `[General] DebugLogging` is now `[DebugLog] Enable` (your old values are carried over on the first start). New switches `[Crops] Enable` and `[Sound] Enable`. The Sound volume settings are unchanged.
- The items, the skill and the sounds are still added when the game starts: restart the game after changing a switch.

## 1.0.0

Initial release.

- Seven craftable one-handed Riding Crops, from the plain leather crop to the finest of the family, using the Club's attack animations.
- Every hit deals blunt damage and makes the target bleed (5 seconds, ignores armor; bleeds do not stack).
- Per-crop damage, bleed, durability, stagger, knockback, stamina, block armor, parry and block force; no secondary attack; last hit of the chain deals 2x damage.
- Upgradeable to quality 4 at the crafting station of each crop (Workbench, Forge or Black Forge, one station level higher per upgrade).
- Own skill: RidingCrop.
- Own swing (whoosh) and hit (slap) sounds.
- Inventory icons for every crop.
- Configuration: `General > Enabled` (master switch), `General > DebugLogging` (extra detail in the BepInEx log), and sound options under `Sound`.
