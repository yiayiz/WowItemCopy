# WowItemCopy

[![release](https://img.shields.io/github/v/release/yiayiz/WowItemCopy?label=release)](https://github.com/yiayiz/WowItemCopy/releases) [![license](https://img.shields.io/github/license/yiayiz/WowItemCopy?label=license)](LICENSE) [![downloads](https://img.shields.io/github/downloads/yiayiz/WowItemCopy/total?label=downloads)](https://github.com/yiayiz/WowItemCopy/releases) ![platform](https://img.shields.io/badge/platform-Windows-blue) ![language](https://img.shields.io/badge/language-C%23%2098.6%25%20%7C%20PowerShell%201.4%25-blue) [![code size](https://img.shields.io/github/languages/code-size/yiayiz/WowItemCopy?label=code%20size)](https://github.com/yiayiz/WowItemCopy) [![last commit](https://img.shields.io/github/last-commit/yiayiz/WowItemCopy?label=last%20commit)](https://github.com/yiayiz/WowItemCopy/commits/main)

**English** | [中文](README.zh-CN.md)

> This tool dates back to 2016, originally written to re-equip bot characters on the Xinying Tech WoW 3.3.5 server. Now cleaned up and open-sourced.

A World of Warcraft (3.3.5 / Wrath of the Lich King) character gear copy tool: copies the source character sets configured in `RCDB.xls` (equipment, bag items, enchants, gems, random properties, etc.) to the target character's `character_inventory` and `item_instance` tables.

![UI](docs/images/wow.png)

## About

- Replaces the gear of all level 80 characters (including bots) with PVE or PVP best-in-slot sets (with gems and enchants).
- In principle works with open-source WoW 3.3.5 **TrinityCore** servers.
- Start the server before loading or copying.
- **Single copy**: enter a character name, click "Load", pick the talent spec, then click "Single copy". Note: this clears the target character's bags.
- **Copy all**: iterates over all level 80 characters and replaces their gear with the best-in-slot set for their talent spec (not recommended).
- After copying, log out and back in with the character for the changes to take effect; for bot characters, take the bot offline and online again.

### About TrinityCore

TrinityCore is the most well-known open-source server framework for World of Warcraft, written in C++ and licensed under GPL-2.0, maintained by the TrinityCore organization on GitHub (over 11,000 stars), the most starred project among WoW emulator projects.

## Features

- Matches source character sets by **class + talent + PVE/PVP** and copies them to the target character
- Supports **single copy** (enter a character name) and **copy all** (all level 80 characters)
- Automatically remaps `bag` GUIDs for bag items (items inside bags point to the newly generated bag GUID)
- Delete + insert run in a single database transaction; failures roll back automatically, leaving no partial data
- Single connection + batch inserts; copy-all queries the max ID only once, so it is fast
- Validates the data file at startup (required columns, valid values) and shows a dialog instead of crashing

## Requirements

- Windows 10 / 11, .NET Framework 4.8
- MySQL database (`characters` database with `characters`, `character_inventory`, `item_instance` tables)
- Data file `RCDB.xls` (next to `WowItemCopy.exe`; or set the `WOWITEMCOPY_DATA` environment variable)

## Configure the database connection

Edit `WowItemCopy.exe.config` (`WowItemCopy\app.config` in the source):

```xml
<appSettings>
  <add key="ConnStr" value="server=127.0.0.1;port=3306;database=characters;uid=root;pwd=your_password;charset=gbk"/>
</appSettings>
```

You can also skip the config file and set the `WOWITEMCOPY_CONNSTR` environment variable (takes precedence).

## Usage

1. Start `WowItemCopy.exe`; the log area shows source database statistics (classes, sets, records).
2. Enter the target character name and click **Load**: shows level, class, and loads the three talent spec names for that class.
3. Choose **PVE / PVP** and the **talent** (1st / 2nd / 3rd spec).
4. Click **Single copy** to copy the current character only; click **Copy all** to overwrite all level 80 characters (asks for confirmation).
5. The log area shows the copy result for each character.

> Talent note: click "Talent info" to see the 1/2/3 talent names for each class.

## Data file `RCDB.xls`

The first row is the header; at least these columns are required (case-insensitive):

`guid, itemEntry, owner_guid, creatorGuid, giftCreatorGuid, count, duration, charges, flags, enchantments, randomPropertyId, durability, playedTime, text, bag, slot, name, class, level, talent, ispvp`

- Each row is one item record (item instance + owning character info).
- `class` is the class ID (1 Warrior, 2 Paladin, 3 Hunter, 4 Rogue, 5 Priest, 6 Death Knight, 7 Shaman, 8 Mage, 9 Warlock, 11 Druid).
- `talent` is the talent index (1 / 2 / 3); `ispvp` is 0 (PVE) or 1 (PVP).
- Each `(class, talent, ispvp)` combination maps to one source character (`owner_guid`); if a combination has multiple source characters, the tool picks the one with the most items and reports it.
- `bag` = 0 means the item sits directly in a bag slot; non-zero means it is inside a bag item whose `guid` is that value (remapped to a new GUID when copying).

## Build from source

### Option 1: Visual Studio

Open `WowItemCopy.sln` with Visual Studio 2022 (requires the **.NET Framework 4.8 developer pack**), restore NuGet packages and build.

### Option 2: Command line (.NET SDK only)

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

The script downloads the .NET Framework 4.8 reference assemblies (`Microsoft.NETFramework.ReferenceAssemblies.net48`) and builds; output is `WowItemCopy\bin\Release\WowItemCopy.exe`. `RCDB.xls` is copied to the output folder automatically.

## Repository layout

```
WowItemCopy.sln
WowItemCopy/            Main app (WinForms UI)
  Main.cs / Main.Designer.cs
  Program.cs
  app.config            Database connection string
  RCDB.xls              Source character set data
W.BLL/                  Business logic (set matching, GUID remapping, transactional copy)
W.DAL/                  Data access (Dapper + MySql.Data)
W.Common/               Excel reading (NPOI), field parsing
W.Model/                Entity models
packages/               NuGet packages (Dapper / MySql.Data / NPOI / SharpZipLib)
docs/images/            Screenshots
build.ps1               Command-line build script
```

## Changelog

### v1.10 (fix release)

- Fixed inverted PVE/PVP filter (previously both PVE and PVP copied PVP data)
- "Copy all" now uses the PVE/PVP and talent selected in the UI instead of always PVP + first talent
- Fixed bag item `bag` field not being remapped to the new GUID, and validates that the bag reference exists
- Delete + insert now share one connection and one transaction, rolling back on failure; inserts are batched and checked
- Copy-all queries the max ID once and only queries level 80 characters; removed O(n²) code and pointless waits
- Data file is read from the program directory (no longer depends on the working directory); startup load failures show a dialog
- Excel reading supports `.xls` / `.xlsx` (case-insensitive extension) and validates required columns and values
- Background thread uses `async/await`; no cross-thread control access; removed `Thread.Abort()`
- Validates that a talent is selected and the character name matches the loaded one before copying
- When a combination has multiple source characters, picks the one with the most items and reports it; validates duplicate slots
- Removed unused code files, commented-out SQL and old configuration

## Version history

| Version | Notes | Download |
| --- | --- | --- |
| [v1.10 (fix release)](https://github.com/yiayiz/WowItemCopy/releases/tag/v1.10) (latest) | First public release: fixed inverted PVE/PVP filter, bag `bag` GUID remapping, delete + insert transaction, batch inserts, data file path, `.xls` / `.xlsx` support, `async/await`, argument validation, etc. | [WowItemCopy-v1.10-win-x64.zip](https://github.com/yiayiz/WowItemCopy/releases/download/v1.10/WowItemCopy-v1.10-win-x64.zip) |

## Disclaimer

This project is for learning and personal private servers only; it is not affiliated with Blizzard Entertainment / NetEase. Copying overwrites the target character's gear data — **back up your database before use**.

## License

[MIT](LICENSE)
