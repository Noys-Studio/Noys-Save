using System;
using System.Collections;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

namespace Noys.Save
{
    /// <summary>
    /// Holds two things:
    ///   - The variable definitions (_saveVariables): name, collection, type and default value.
    ///     These are saved in this asset and are the same for every player.
    ///   - The player's values (SaveVariablesUser): one value per variable, matched by GUID.
    ///     These live only in memory and are what gets written to the save file.
    /// Lookups by name and GUID are kept in dictionaries, rebuilt whenever the lists change.
    /// Most code should go through NoysSave.Instance instead of using this class directly.
    /// </summary>
    [Serializable]
    public class SaveVariableController : ScriptableObject
    {
        [SerializeField]
        private List<SaveVariable> _saveVariables;
        [NonSerialized]
        private Dictionary<Guid, int> _guidToSaveVariableIdx;
        [NonSerialized]
        private Dictionary<string, Guid> _nameToSaveVariableGuid;

        [NonSerialized]
        private List<SaveVariableUser> _saveVariablesUser;
        [NonSerialized]
        private Dictionary<Guid, int> _guidToSaveVariableUserIdx;

        /// <summary>
        /// The player's current values, in memory. Null until a game is loaded or started.
        /// If you replace this list, call InitializeSaveVariablesUserDictionary() afterwards.
        /// </summary>
        public List<SaveVariableUser> SaveVariablesUser
        {
            get { return _saveVariablesUser; }
            set { _saveVariablesUser = value; }
        }

        /// <summary>
        /// Rebuilds the name → GUID and GUID → index lookups for the variable definitions.
        /// </summary>
        public void InitializeSaveVariablesDictionaries()
        {
            if (_saveVariables == null)
            {
                _saveVariables = new List<SaveVariable>();
            }

            _guidToSaveVariableIdx = new Dictionary<Guid, int>();
            _nameToSaveVariableGuid = new Dictionary<string, Guid>();

            for (int i = 0; i < _saveVariables.Count; i++)
            {
                SaveVariable sv = _saveVariables[i];
                _guidToSaveVariableIdx.Add(sv.Guid, i);
                _nameToSaveVariableGuid.Add(sv.Name, sv.Guid);
            }
        }

        /// <summary>
        /// Resets ALL of the player's values to their defaults, in memory. Use it to start a new game.
        /// To load an existing save, use NoysSave.Load() instead.
        /// Careful: if Save() is called afterwards, the save file is overwritten with these defaults.
        /// </summary>
        public void InitializeSaveVariablesUser()
        {
            if (_saveVariables == null)
            {
                _saveVariables = new List<SaveVariable>();
            }

            _saveVariablesUser = new List<SaveVariableUser>();
            for (int i = 0; i < _saveVariables.Count; i++)
            {
                SaveVariable sv = _saveVariables[i];
                SaveVariableUser svu = new SaveVariableUser()
                {
                    GuidAsString = sv.GuidAsString,
                    Value = sv.DefaultValue,
                };
                _saveVariablesUser.Add(svu);
            }
        }

        /// <summary>
        /// Builds the player's values from the variable definitions, using the loaded values where they exist.
        /// The definitions are the source of truth: a variable added after the file was saved gets its
        /// default value, and saved values for variables that no longer exist are dropped.
        /// Values are matched by GUID, so the order in the file does not matter.
        /// </summary>
        /// <param name="loaded">Values read from the save file, or null if there is no file.</param>
        public void MergeLoadedValues(List<SaveVariableUser> loaded)
        {
            if (_saveVariables == null)
            {
                _saveVariables = new List<SaveVariable>();
            }

            Dictionary<Guid, string> savedValues = new Dictionary<Guid, string>();
            if (loaded != null)
            {
                foreach (SaveVariableUser svu in loaded)
                {
                    // Skip broken entries. If a GUID appears twice, the first value wins.
                    if (svu != null &&
                        Guid.TryParse(svu.GuidAsString, out Guid guid) &&
                        !savedValues.ContainsKey(guid))
                    {
                        savedValues.Add(guid, svu.Value);
                    }
                }
            }

            _saveVariablesUser = new List<SaveVariableUser>(_saveVariables.Count);
            foreach (SaveVariable sv in _saveVariables)
            {
                _saveVariablesUser.Add(new SaveVariableUser()
                {
                    GuidAsString = sv.GuidAsString,
                    Value = savedValues.TryGetValue(sv.Guid, out string savedValue) ? savedValue : sv.DefaultValue,
                });
            }

            InitializeSaveVariablesUserDictionary();
        }

        /// <summary>
        /// Rebuilds the GUID → index lookup for the player's values.
        /// </summary>
        public void InitializeSaveVariablesUserDictionary()
        {
            if (_saveVariablesUser == null) _saveVariablesUser = new();

            _guidToSaveVariableUserIdx = new Dictionary<Guid, int>();
            for (int i = 0; i < _saveVariablesUser.Count; i++)
            {
                _guidToSaveVariableUserIdx.Add(_saveVariablesUser[i].Guid, i);
            }
        }

        /// <summary>
        /// Returns the variable definition with this name, or null if there is none.
        /// </summary>
        public SaveVariable GetSaveVariable(string name)
        {
            if (name == null)
            {
                Debug.LogWarning($"'name' parameter in 'GetSaveVariable' cannot be null");
                return null;
            }

            if (_nameToSaveVariableGuid == null || _guidToSaveVariableIdx == null)
                InitializeSaveVariablesDictionaries();

            if (_nameToSaveVariableGuid.TryGetValue(name, out Guid guid) &&
                _guidToSaveVariableIdx.TryGetValue(guid, out int idx))
            {
                return _saveVariables[idx];
            }

            return null;
        }

        /// <summary>
        /// Returns the player's value for the variable with this name, or null if the variable
        /// doesn't exist or no values are loaded yet.
        /// </summary>
        public SaveVariableUser GetSaveVariableUser(string name)
        {
            if (name == null)
            {
                Debug.LogWarning($"'name' parameter in 'GetSaveVariableUser' cannot be null");
                return null;
            }

            if (_nameToSaveVariableGuid == null || _guidToSaveVariableIdx == null)
                InitializeSaveVariablesDictionaries();

            if (_guidToSaveVariableUserIdx != null &&
                _nameToSaveVariableGuid.TryGetValue(name, out Guid guid) &&
                _guidToSaveVariableUserIdx.TryGetValue(guid, out int idx))
            {
                return _saveVariablesUser[idx];
            }

            return null;
        }

#if UNITY_EDITOR
        // Editor-only: managing the definitions. Each definition also has a SaveVariableBackup asset in
        // Assets/SaveVariableBackups, one file per variable, so definitions can be restored if this asset is lost.

        /// <summary>
        /// Editor only. Returns the backup asset of the variable with this GUID, or null if it's missing.
        /// </summary>
        public SaveVariableBackup GetSaveVariableBackup(string guid)
        {
            string assetPath = $"Assets/SaveVariableBackups/{guid}.asset";
            SaveVariableBackup saveVariableBackup = AssetDatabase.LoadAssetAtPath<SaveVariableBackup>(assetPath);

            if (saveVariableBackup == null)
            {
                Debug.LogError($"SaveVariableBackup with GUID {guid} not found at path: {assetPath}");
                return null;
            }

            return saveVariableBackup;
        }

        /// <summary>
        /// Adds a variable definition. This never writes the save file: the next Load()
        /// gives the new variable its default value, and the next Save() writes it.
        /// </summary>
        public void AddSaveVariable(SaveVariable saveVariable)
        {
            if (_saveVariables == null)
            {
                _saveVariables = new List<SaveVariable>();
            }

            _saveVariables.Add(saveVariable);
            InitializeSaveVariablesDictionaries();

            // If a game session is loaded (e.g. in Play mode), add the value now so GetValue works right away.
            if (_saveVariablesUser != null)
            {
                _saveVariablesUser.Add(new SaveVariableUser()
                {
                    GuidAsString = saveVariable.GuidAsString,
                    Value = saveVariable.DefaultValue
                });
                InitializeSaveVariablesUserDictionary();
            }
        }

        /// <summary>
        /// Deletes a variable definition and its backup asset, and removes its value from memory.
        /// The save file is not edited here: the next Load() drops values for variables that
        /// no longer exist, and the next Save() writes the file without them.
        /// </summary>
        public void DeleteVariable(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                Debug.LogWarning("'name' parameter in 'DeleteVariable' cannot be null or empty");
                return;
            }

            if (_nameToSaveVariableGuid == null ||
                _guidToSaveVariableIdx == null)
                InitializeSaveVariablesDictionaries();

            if (!_nameToSaveVariableGuid.TryGetValue(name, out Guid guidToDelete))
            {
                Debug.LogWarning($"SaveVariable with name {name} not found.");
                return;
            }

            _saveVariables.RemoveAt(_guidToSaveVariableIdx[guidToDelete]);
            // Removing an item shifts the later ones, so the lookups must be rebuilt.
            InitializeSaveVariablesDictionaries();
            DeleteSaveVariableBackupByGuid(guidToDelete);

            if (_saveVariablesUser != null)
            {
                _saveVariablesUser.RemoveAll(svu => svu != null &&
                    Guid.TryParse(svu.GuidAsString, out Guid guid) &&
                    guid == guidToDelete);
                InitializeSaveVariablesUserDictionary();
            }
        }

        /// <summary>
        /// Editor only. Deletes the backup asset of the variable with this GUID, if there is one.
        /// </summary>
        public static void DeleteSaveVariableBackupByGuid(Guid guidToDelete)
        {
            // No backups folder yet (e.g. a new project): there is nothing to delete.
            if (!AssetDatabase.IsValidFolder("Assets/SaveVariableBackups"))
            {
                return;
            }

            // Get all ScriptableObject assets in the SaveVariableBackups folder
            string[] guids = AssetDatabase.FindAssets("t:SaveVariableBackup",
                new[] { "Assets/SaveVariableBackups" });

            // Iterate over the found assets
            foreach (string guid in guids)
            {
                // Get the asset path from the GUID
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);

                // Load the asset as a ScriptableObject
                SaveVariableBackup saveVariableBackup = AssetDatabase.LoadAssetAtPath<SaveVariableBackup>(assetPath);

                // Check if the asset's GuidAsString matches the one we want to delete
                if (saveVariableBackup != null && saveVariableBackup.Guid == guidToDelete)
                {
                    // Delete the asset
                    AssetDatabase.DeleteAsset(assetPath);
                    Debug.Log($"Deleted asset at: {assetPath}");
                    AssetDatabase.SaveAssets();
                    AssetDatabase.Refresh();
                    return; // Exit after deletion
                }
            }

            Debug.Log("No asset found with the specified Guid.");
        }
#endif
    }
}
