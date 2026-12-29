# Skill Mastery Redux

A mod for Mount & Blade II: Bannerlord. A hero who has learned the last perk of a skill can go on and learn the perks that were skipped. Skills keep growing at a minimum learning rate past their learning limit, and every attribute point gives bonuses. Companions and AI lords play by the same rules.

The ideas and the original code are by DaveYognaut01 ([Skill Mastery](https://www.nexusmods.com/mountandblade2bannerlord/mods/8280)) and Shadow32055 ([Better Attributes](https://www.nexusmods.com/mountandblade2bannerlord/mods/3434)).

- **Download:** [Nexus Mods](https://www.nexusmods.com/mountandblade2bannerlord/mods/14129)
- **Game version:** 1.5.7 (last version for 1.4.8: tag `last-1.4.8`)
- **Required:** [Harmony](https://www.nexusmods.com/mountandblade2bannerlord/mods/2006), [UIExtenderEx](https://www.nexusmods.com/mountandblade2bannerlord/mods/2102)
- **Optional:** [Mod Configuration Menu](https://www.nexusmods.com/mountandblade2bannerlord/mods/612), for changing the settings in game

## Features

All features, with their settings and source files, are listed in [FEATURES.md](FEATURES.md).

## Building

Create a file named `supported-game-versions.txt` one folder above this one, with a single line: `v1.5.7`. Then run:

```
dotnet build SkillMasteryRedux.csproj -c Release
```

## License

The permissions of the original Skill Mastery mod, see [LICENSE.txt](_Module/LICENSE.txt). The attribute bonuses are under the [AGPL-3.0](_Module/LICENSE-BetterAttributes-AGPL-3.0.txt), like Better Attributes.
