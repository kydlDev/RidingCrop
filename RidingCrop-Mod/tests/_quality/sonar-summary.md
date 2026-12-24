# SonarQube RidingCrop - OK (Medium/High impact issues: 0; Sonar server gate: ERROR)

Run 2026-12-24 00:11:53, http://localhost:9000/dashboard?id=RidingCrop

| Measure | Value |
|---|---|
| branch_coverage | 100.0 |
| bugs | 0 |
| code_smells | 4 |
| coverage | 100.0 |
| duplicated_lines_density | 0.0 |
| line_coverage | 100.0 |
| ncloc | 1780 |
| reliability_rating | 1.0 |
| security_hotspots | 0 |
| security_rating | 1.0 |
| sqale_rating | 1.0 |
| vulnerabilities | 0 |

## Open issues (4), most severe first

- [MINOR CODE_SMELL] RidingCrop-Mod/src/Configuration/ModSettings.cs :64 - Define a constant instead of using this literal 'Sound' 5 times. (csharpsquid:S1192)
- [MINOR CODE_SMELL] RidingCrop-Mod/src/Configuration/ModSettings.cs :53 - Define a constant instead of using this literal 'General' 5 times. (csharpsquid:S1192)
- [MINOR CODE_SMELL] RidingCrop-Mod/src/Bootstrap/Plugin.cs :54 - Remove the unused local variable 'adminShared'. (csharpsquid:S1481)
- [INFO CODE_SMELL] RidingCrop-Mod/tests/Unit/CropRecipeDataTests.cs :65 - Call independent Assert statements from inside an Assert.Multiple (external_roslyn:NUnit2045)
