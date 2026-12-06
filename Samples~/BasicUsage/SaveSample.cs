using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Noys.Save.Samples
{
    /// <summary>
    /// A small on-screen demo of Noys Save. Change some values, save, stop the game,
    /// press Play again, and the values come back.
    ///
    /// The panel is drawn with IMGUI (OnGUI), so it works in any project: no TextMeshPro,
    /// UI package or Input System needed.
    ///
    /// Before pressing Play, create the save variables it uses with
    /// Noys > NoysSave > Samples > Create Sample Variables.
    /// </summary>
    public class SaveSample : MonoBehaviour
    {
        /// <summary>
        /// An example of your own class saved in a list. It only needs [Serializable].
        /// </summary>
        [Serializable]
        public class SampleItem
        {
            public string Name;
            public int Amount;
        }

        // The save variables this sample uses. SaveSampleSetup (Editor folder) creates them.
        public const string CoinsVariable = "SampleCoins";
        public const string PlayerNameVariable = "SamplePlayerName";
        public const string MusicVolumeVariable = "SampleMusicVolume";
        public const string LastSavedVariable = "SampleLastSaved";
        public const string UnlockedLevelsVariable = "SampleUnlockedLevels";
        public const string InventoryVariable = "SampleInventory";

        public static readonly string[] AllVariables =
        {
            CoinsVariable, PlayerNameVariable, MusicVolumeVariable,
            LastSavedVariable, UnlockedLevelsVariable, InventoryVariable,
        };

        // The sample uses its own save file, "sample.ns", so it never touches your game's saves.
        private const string SaveFileName = "sample";

        private static readonly string[] ItemNames = { "Apple", "Rope", "Lantern", "Map", "Compass" };

        // The values shown on screen. The game works with these while playing,
        // and copies them into Noys Save when saving.
        private int _coins;
        private string _playerName = "";
        private float _musicVolume;
        private DateTime _lastSaved;
        private List<int> _unlockedLevels = new List<int>();
        private List<SampleItem> _inventory = new List<SampleItem>();

        private bool _variablesExist;
        private string _status = "";
        private Vector2 _scroll;

        private void Start()
        {
            _variablesExist = AllVariablesExist();
            if (!_variablesExist)
            {
                return;
            }

            // Pick the save file, then load it. If the file doesn't exist yet,
            // Load() gives every variable its default value.
            NoysSave.Instance.PrepareSaveFile(SaveFileName);
            Load();
        }

        private static bool AllVariablesExist()
        {
            foreach (string name in AllVariables)
            {
                if (NoysSave.Instance.GetSaveVariable(name) == null)
                {
                    return false;
                }
            }
            return true;
        }

        // ---- Talking to Noys Save ----

        private void Load()
        {
            NoysSave.Instance.Load();
            ReadValuesFromNoysSave();
            _status = "Loaded.";
        }

        private void Save()
        {
            WriteValuesToNoysSave();
            NoysSave.Instance.Save();
            _status = "Saved.";
        }

        private async void SaveAsync()
        {
            WriteValuesToNoysSave();
            _status = "Saving in the background...";
            await NoysSave.Instance.SaveAsync();
            _status = "Saved (async).";
        }

        private void NewGame()
        {
            // Resets every value to its default, in memory only. The file changes when you save.
            NoysSave.Instance.InitializeSaveVariablesDictionaries();
            NoysSave.Instance.InitializeSaveVariablesUser();
            NoysSave.Instance.InitializeSaveVariablesUserDictionary();
            ReadValuesFromNoysSave();
            _status = "New game: values reset to their defaults. Save to keep them.";
        }

        private void DeleteSave()
        {
            NoysSave.Instance.DeleteSaveFile();
            _status = "Save file deleted. The values on screen stay until you load or start a new game.";
        }

        private void ReadValuesFromNoysSave()
        {
            _coins = NoysSave.Instance.GetValue<int>(CoinsVariable);
            _playerName = NoysSave.Instance.GetValue<string>(PlayerNameVariable) ?? "";
            _musicVolume = NoysSave.Instance.GetValue<float>(MusicVolumeVariable);
            _lastSaved = NoysSave.Instance.GetValue<DateTime>(LastSavedVariable);
            _unlockedLevels = NoysSave.Instance.GetValue<List<int>>(UnlockedLevelsVariable);
            _inventory = NoysSave.Instance.GetValueAsGenericList<SampleItem>(InventoryVariable);
        }

        private void WriteValuesToNoysSave()
        {
            _lastSaved = DateTime.Now;

            NoysSave.Instance.SetValue(CoinsVariable, _coins);
            NoysSave.Instance.SetValue(PlayerNameVariable, _playerName);
            NoysSave.Instance.SetValue(MusicVolumeVariable, _musicVolume);
            NoysSave.Instance.SetValue(LastSavedVariable, _lastSaved);
            NoysSave.Instance.SetValue(UnlockedLevelsVariable, _unlockedLevels);
            NoysSave.Instance.SetValueFromGenericList(InventoryVariable, _inventory);
        }

        // ---- The on-screen panel ----

        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(20, 20, 460, Screen.height - 40), GUI.skin.box);
            _scroll = GUILayout.BeginScrollView(_scroll);

            GUILayout.Label("Noys Save: Basic Usage");
            GUILayout.Space(8);

            if (!_variablesExist)
            {
                GUILayout.Label("This sample's save variables don't exist yet.\n\n" +
                    "Stop the game, run Noys > NoysSave > Samples > Create Sample Variables, " +
                    "then press Play again.");
            }
            else
            {
                DrawValues();
                GUILayout.Space(12);
                DrawButtons();
                GUILayout.Space(12);
                GUILayout.Label(_status);
                GUILayout.Space(8);
                GUILayout.Label("Save file: " + Path.Combine(Application.persistentDataPath, SaveFileName + ".ns"));
                GUILayout.Label("In the editor the file is plain JSON. Open it to see how the values are stored.");
            }

            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        private void DrawValues()
        {
            // int
            GUILayout.BeginHorizontal();
            GUILayout.Label("Coins: " + _coins, GUILayout.Width(200));
            if (GUILayout.Button("-10")) _coins -= 10;
            if (GUILayout.Button("+10")) _coins += 10;
            GUILayout.EndHorizontal();

            // string
            GUILayout.Label("Player name:");
            _playerName = GUILayout.TextField(_playerName, 30);

            // float
            GUILayout.Label("Music volume: " + _musicVolume.ToString("0.00"));
            _musicVolume = GUILayout.HorizontalSlider(_musicVolume, 0f, 1f);
            GUILayout.Space(6);

            // List<int>
            string levels = _unlockedLevels.Count == 0 ? "none" : string.Join(", ", _unlockedLevels);
            GUILayout.Label("Unlocked levels: " + levels);
            if (GUILayout.Button("Unlock next level"))
            {
                _unlockedLevels.Add(_unlockedLevels.Count + 1);
            }

            // List of a custom class
            GUILayout.Label("Inventory (a list of a custom class):");
            if (_inventory.Count == 0)
            {
                GUILayout.Label("    empty");
            }
            foreach (SampleItem item in _inventory)
            {
                GUILayout.Label("    " + item.Name + " x" + item.Amount);
            }
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Add random item"))
            {
                _inventory.Add(new SampleItem
                {
                    Name = ItemNames[UnityEngine.Random.Range(0, ItemNames.Length)],
                    Amount = UnityEngine.Random.Range(1, 10),
                });
            }
            if (GUILayout.Button("Clear inventory")) _inventory.Clear();
            GUILayout.EndHorizontal();

            // DateTime (set automatically when saving)
            string lastSaved = _lastSaved == default ? "never" : _lastSaved.ToString("g");
            GUILayout.Label("Last saved: " + lastSaved);
        }

        private void DrawButtons()
        {
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Save")) Save();
            if (GUILayout.Button("Save Async")) SaveAsync();
            if (GUILayout.Button("Load")) Load();
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("New Game")) NewGame();
            if (GUILayout.Button("Delete Save File")) DeleteSave();
            GUILayout.EndHorizontal();
        }
    }
}
