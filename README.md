# Noys Save

A save system for Unity, built for and used in Crafted Mayhem's games.

Written by Ramis Lao.

Designers create save variables from an editor window. Code reads and writes them by name, with type checking. The save file is written safely, so a crash in the middle of a save can't destroy the player's progress.

![Creating a save variable in the editor window](Docs~/editor-window.gif)

## Features

- **Save variables made in the editor.** Each variable has a name, a collection (category), a type and a default value. No code changes needed to add one.
- **Typed access by name.** `GetValue<int>("MoneyAmount")`, `SetValue("MoneyAmount", 250)`. Asking for the wrong type throws a clear error.
- **Supported types:** `int`, `long`, `float`, `double`, `bool`, `string`, `DateTime`, `List<int>`, `List<string>`, and lists of your own `[Serializable]` classes or structs.
- **Game updates don't break saves.** Variables added in an update get their default value; variables removed in an update are dropped.
- **Crash-safe writes.** The file is written to a temp file first, then swapped in. The previous save is kept as a backup and loaded automatically if the main file is damaged.
- **The same on every machine.** Numbers and dates are written in one fixed format, so a save made on a Spanish or German system loads correctly anywhere.
- **Async saving** without blocking the main thread.
- **Multiple save files** (save slots).
- **Readable JSON while developing, compressed in release builds** (see [Save file format](#save-file-format)).

## Requirements

- Unity 6000.0 or newer.
- No other packages.

## Installation

In Unity, open **Window > Package Manager**, click **+**, choose **Install package from git URL** and enter:

```
https://github.com/Noys-Studio/Noys-Save.git
```

You can also copy the repository into your project's `Assets` or `Packages` folder.

## Try the sample

The fastest way to see Noys Save working, without writing any code:

1. In **Package Manager**, select **Noys Save**, open the **Samples** tab and click **Import** next to **Basic Usage**.
2. Run **Noys > NoysSave > Samples > Create Sample Variables**. This adds the six variables the sample uses, in a collection called *Samples*.
3. Open the **BasicUsage** scene and press **Play**.

An on-screen panel lets you change a few values (coins, a name, a volume slider, unlocked levels and an inventory), then save, load, start a new game or delete the save. Stop the game, press Play again, and your values are still there. The sample uses its own save file, `sample.ns`, so it never touches your game's saves.

When you're done, you can delete the sample's variables from the `SaveVariableController` asset's Inspector.

## Quick start

### 1. Create your variables

Open **Noys > NoysSave > SaveVariable > Create New**. Pick a collection, type a name and description, choose a type and set the default value, then click **Create SaveVariable**.

The first time you use Noys Save, it creates two assets in `Assets/Resources/NoysSave/`:

- `SaveVariableController.asset`: every variable definition.
- `NoysSaveSettings.asset`: the settings.

Each variable also gets its own backup asset in `Assets/SaveVariableBackups/`, so the definitions can be restored if the controller asset is ever lost. Commit all of these to version control.

To add your own collections, use **Noys > NoysSave > CollectionEnumType > Create New**.

### 2. Start a new game or load one

```csharp
using Noys.Save;

// New game: every variable starts at its default value.
NoysSave.Instance.PrepareSaveFile("slot1");
NoysSave.Instance.InitializeSaveVariablesDictionaries();
NoysSave.Instance.InitializeSaveVariablesUser();
NoysSave.Instance.InitializeSaveVariablesUserDictionary();

// Continue: load the file. Missing variables get their default value.
NoysSave.Instance.PrepareSaveFile("slot1");
NoysSave.Instance.Load();
```

`PrepareSaveFile("slot1")` selects the file `slot1.ns` in `Application.persistentDataPath`. Use a different name for each save slot.

### 3. Read and write values

```csharp
int money = NoysSave.Instance.GetValue<int>("MoneyAmount");
NoysSave.Instance.SetValue("MoneyAmount", money + 100);

List<string> unlocked = NoysSave.Instance.GetValue<List<string>>("UnlockedAreas");
```

`SetValue` only changes the value in memory. Nothing is written until you save.

### 4. Lists of your own classes

Make the class `[Serializable]` and use a variable of type **ListString**:

```csharp
[Serializable]
public class Picture
{
    public string ID;
    public float PriceMultiplier;
}

NoysSave.Instance.SetValueFromGenericList("Pictures", pictures);
List<Picture> loaded = NoysSave.Instance.GetValueAsGenericList<Picture>("Pictures");
```

Each item is stored with Unity's `JsonUtility`, so the same rules apply: public fields and `[SerializeField]` private fields are saved; properties and dictionaries are not. For dictionaries, use the included `SerializableDictionary<TKey, TValue>`.

### 5. Save

```csharp
NoysSave.Instance.Save();              // blocks until written
await NoysSave.Instance.SaveAsync();   // writes without blocking the main thread
```

## Save file format

Each save slot is up to three files in `Application.persistentDataPath`:

| File | What it is |
|---|---|
| `slot1.ns` | The current save. |
| `slot1.ns.bak` | The previous save. Loaded automatically if `slot1.ns` is missing or damaged. |
| `slot1.ns.tmp` | Only exists for a moment while saving. |

The file has two modes:

- **Editor and development builds:** plain, indented JSON. You can open your save in any text editor while working on the game.
- **Release builds:** the same JSON, compressed with GZip. The file is smaller and can't be read or edited in a text editor. Turn this off with **Compress In Release Builds** in `NoysSaveSettings.asset`.

Loading detects the mode by itself, so either kind of file always loads, whatever the setting.

> **Compression is not security.** Anyone can decompress a GZip file. It stops casual players from editing their save in a text editor, and nothing more. No protection inside a save file can stop a determined player, because the game itself has to be able to read it. If something matters beyond the player's own game, such as purchases or leaderboards, check it on a server.

## Updating your game

You can add and delete variables between versions of your game:

- **Added variables** get their default value when an older save is loaded.
- **Deleted variables** are dropped from the file at the next save.
- **Changing a default value** only affects players who don't have a saved value yet.

Values are matched by a GUID, not by position or name, so the order of the variables doesn't matter.

Things the system can't handle for you:

- **Changing a variable's type.** The old saved value may not convert. Create a new variable instead.
- **Values that depend on progress.** A new variable starts at its default value even for players who are far into the game. Fix those up in your own load code if needed.

## Editor tools

- **Noys > NoysSave > SaveVariable > Create New:** create variables.
- **Noys > NoysSave > CollectionEnumType > Create New:** create collections.
- **The `SaveVariableController` asset's Inspector:** see every variable, delete a variable (with confirmation), change a default value, and delete the current save file.

## Tests

EditMode tests live in `Tests/Editor` and cover value conversion (including systems set to other languages), merging saves after game updates, and file handling (both file modes, the backup, and damaged files). They need Unity's Test Framework package.

Open **Window > General > Test Runner**, choose **EditMode** and click **Run All**. If you installed Noys Save from a git URL, first add it to `testables` in your project's `Packages/manifest.json` so the tests show up:

```json
"testables": [ "com.noysstudio.save" ]
```

## Known limits

- `NoysSave` is a singleton that loads its assets from `Resources`, so a project has one set of variables.
- The `NoysSave` class itself isn't covered by unit tests, because it depends on `Resources` and `persistentDataPath`. The parts below it (file handling, value conversion, merging) are where the logic lives and are what the tests cover.

## Credits

`FileDataHandler.cs` started from, and `SerializableDictionary.cs` is based on, Trever Mock's [save-load-system](https://github.com/shapedbyrainstudios/save-load-system) (MIT License). See [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).

## License

MIT License. See [LICENSE.md](LICENSE.md).
