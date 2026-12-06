using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

namespace Noys.Save
{
    /// <summary>
    /// The main entry point of Noys Save. Use NoysSave.Instance to read and write save variables
    /// by name, and to load and save files.
    ///
    /// Typical flow:
    ///   New game:  PrepareSaveFile(name) → InitializeSaveVariablesDictionaries() →
    ///              InitializeSaveVariablesUser() → InitializeSaveVariablesUserDictionary()
    ///   Continue:  PrepareSaveFile(name) → Load()
    ///   Then:      GetValue / SetValue during the game, and Save() or SaveAsync() to write the file.
    ///
    /// The variable definitions live in Resources/NoysSave/SaveVariableController.asset and the
    /// settings in Resources/NoysSave/NoysSaveSettings.asset. In the editor, both are created
    /// automatically the first time they are needed.
    /// </summary>
    public class NoysSave
    {
        // Static instance to hold the singleton
        private static NoysSave _instance;
        private static SaveVariableController _saveVariableController;
        private static NoysSaveSettings _noysSaveSettings;
        private static FileDataHandler _fileDataHandler;
        private static string _selectedSaveFile;

        /// <summary>
        /// The single NoysSave instance. Created the first time it's accessed.
        /// </summary>
        public static NoysSave Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new NoysSave();
                }
                return _instance;
            }
        }

        /// <summary>
        /// The asset that holds every variable definition and the player's current values.
        /// </summary>
        public SaveVariableController SaveVariableController => _saveVariableController;

        // Private constructor to prevent external instantiation
        private NoysSave()
        {
            _saveVariableController =
                Resources.Load<SaveVariableController>("NoysSave/SaveVariableController");
#if UNITY_EDITOR
            if (_saveVariableController == null)
            {
                _saveVariableController = ScriptableObject.CreateInstance<SaveVariableController>();

                string savePath = "Assets/Resources/NoysSave/SaveVariableController.asset";
                string directoryPath = Path.GetDirectoryName(savePath);

                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                    Debug.Log($"Directory created: {directoryPath}");
                }

                AssetDatabase.CreateAsset(_saveVariableController, savePath);
            }
#endif

            _noysSaveSettings = Resources.Load<NoysSaveSettings>("NoysSave/NoysSaveSettings");

#if UNITY_EDITOR
            if (_noysSaveSettings == null)
            {
                _noysSaveSettings = ScriptableObject.CreateInstance<NoysSaveSettings>();

                string savePath = "Assets/Resources/NoysSave/NoysSaveSettings.asset";
                string directoryPath = Path.GetDirectoryName(savePath);

                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                    Debug.Log($"Directory created: {directoryPath}");
                }

                AssetDatabase.CreateAsset(_noysSaveSettings, savePath);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
#endif
        }

        /// <summary>
        /// Builds the name and GUID lookups for the variable definitions.
        /// Load() does this for you; call it yourself before starting a new game.
        /// </summary>
        public void InitializeSaveVariablesDictionaries()
        {
            _saveVariableController.InitializeSaveVariablesDictionaries();
        }

        /// <summary>
        /// Resets ALL of the player's values to their defaults, in memory. Use it to start a new game.
        /// To load an existing save, use Load() instead.
        /// Careful: if Save() is called afterwards, the save file is overwritten with these defaults.
        /// </summary>
        public void InitializeSaveVariablesUser()
        {
            _saveVariableController.InitializeSaveVariablesUser();
        }

        /// <summary>
        /// Builds the lookup for the player's values. Load() does this for you;
        /// call it yourself after InitializeSaveVariablesUser() when starting a new game.
        /// </summary>
        public void InitializeSaveVariablesUserDictionary()
        {
            _saveVariableController.InitializeSaveVariablesUserDictionary();
        }

        /// <summary>
        /// Selects which save file to use. The file is "fileName.ns" in Application.persistentDataPath.
        /// Call it before Load(), Save() or DeleteSaveFile(). Use different names for different save slots.
        /// </summary>
        public void PrepareSaveFile(string fileName = null)
        {
            _selectedSaveFile = fileName;
            _fileDataHandler = CreateFileDataHandler(_selectedSaveFile);
        }

        private FileDataHandler CreateFileDataHandler(string fileName)
        {
            string fullFileName = fileName + ".ns";
            // Debug.isDebugBuild is true in the editor and in development builds:
            // keep the file as readable JSON there, and compress it only in release builds.
            bool compress = _noysSaveSettings.CompressInReleaseBuilds && !Debug.isDebugBuild;
            return new FileDataHandler(Application.persistentDataPath, fullFileName, compress);
        }

        /// <summary>
        /// Returns the player's current value for a variable.
        /// T must match the variable's type: int, long, float, double, bool, string, DateTime,
        /// List&lt;int&gt; or List&lt;string&gt;. For lists of your own classes, use GetValueAsGenericList.
        /// </summary>
        /// <returns>The value; default(T) if the variable doesn't exist or its value is empty
        /// (an empty list for list types).</returns>
        /// <exception cref="InvalidOperationException">T doesn't match the variable's type.</exception>
        public T GetValue<T>(string name)
        {
            SaveVariable saveVariable = _saveVariableController.GetSaveVariable(name);
            if (saveVariable == null)
            {
                Debug.LogWarning($"SaveVariable with name: {name} not found");
                return default;
            }

            SaveVariableUser saveVariableUser = _saveVariableController.GetSaveVariableUser(name);
            if (saveVariableUser == null)
            {
                Debug.LogWarning($"SaveVariableUser with name: {name} not found");
                return default;
            }

            Type savedType = DataTypeHandler.GetTypeFromEnum(saveVariable.DataType);
            if (savedType == typeof(T))
            {
                // Lists handle an empty value themselves: it loads as an empty list, not null.
                if (String.IsNullOrEmpty(saveVariableUser.Value) && !DataTypeHandler.IsListType(typeof(T)))
                {
                    return default;
                }
                return DataTypeHandler.ConvertStringToType<T>(saveVariableUser.Value);
            }
            else
            {
                throw new InvalidOperationException($"SaveVariable {saveVariable.Name}" +
                    $"is not of type {typeof(T)}.");
            } 
        }

        // PlayerPrefs helpers: for settings that should live outside the save file
        // (volume, language, "a save file exists"...). They are thin wrappers around Unity's PlayerPrefs.

        public string GetPlayerPrefString(string key, string defaultValue = "")
        {
            return PlayerPrefs.GetString(key, defaultValue);
        }

        public float GetPlayerPrefFloat(string key, float defaultValue = 0)
        {
            return PlayerPrefs.GetFloat(key, defaultValue);
        }

        public int GetPlayerPrefInt(string key, int defaultValue = 0)
        {
            return PlayerPrefs.GetInt(key, defaultValue);
        }

        public bool GetPlayerPrefBool(string key, bool defaultValue = false)
        {
            return PlayerPrefs.GetInt(key, defaultValue ? 1 : 0) == 1;
        }

        /// <summary>
        /// Returns a list of your own [Serializable] class or struct, saved with SetValueFromGenericList.
        /// The variable must be of type ListString. Each item is stored as JSON (via JsonUtility),
        /// so only fields JsonUtility can serialize are kept.
        /// </summary>
        /// <returns>The list; an empty list if nothing was saved; null if the variable doesn't exist.</returns>
        /// <exception cref="InvalidOperationException">The stored value can't be read as a list of T.</exception>
        public List<T> GetValueAsGenericList<T>(string name)
        {
            SaveVariable saveVariable = _saveVariableController.GetSaveVariable(name);
            if (saveVariable == null)
            {
                Debug.LogWarning($"SaveVariable with name: {name} not found");
                return default;
            }

            SaveVariableUser saveVariableUser = _saveVariableController.GetSaveVariableUser(name);
            if (saveVariableUser == null)
            {
                Debug.LogWarning($"SaveVariableUser with name: {name} not found");
                return default;
            }

            // An empty value (e.g. an empty default) is an empty list.
            if (String.IsNullOrEmpty(saveVariableUser.Value))
            {
                return new List<T>();
            }

            try
            {
                List<string> strings = DataTypeHandler.ConvertStringToType<List<string>>(saveVariableUser.Value);
                return DataTypeHandler.ConvertJsonStringListToGenericList<T>(strings);
            }
            catch
            {
                throw new InvalidOperationException($"Could not deserialize SaveVariable {saveVariable.Name}" +
                    $"to List of {typeof(T)}.");
            }
        }

        /// <summary>
        /// Sets the player's value for a variable, in memory. Call Save() or SaveAsync() to write it to disk.
        /// T must match the variable's type (see GetValue).
        /// </summary>
        /// <exception cref="InvalidOperationException">T doesn't match the variable's type.</exception>
        public void SetValue<T>(string name, T value)
        {
            SaveVariable saveVariable = _saveVariableController.GetSaveVariable(name);
            if (saveVariable == null)
            {
                Debug.LogWarning($"SaveVariable with name: {name} not found");
                return;
            }

            SaveVariableUser saveVariableUser = _saveVariableController.GetSaveVariableUser(name);
            if (saveVariableUser == null)
            {
                Debug.LogWarning($"SaveVariableUser with name: {name} not found");
                return;
            }

            Type savedType = DataTypeHandler.GetTypeFromEnum(saveVariable.DataType);
            if (savedType == typeof(T))
            {
                saveVariableUser.Value = DataTypeHandler.ConvertObjectToString(value, saveVariable.DataType);
            }
            else
            {
                throw new InvalidOperationException($"SaveVariable {saveVariable.Name} " +
                    $"is not of type {typeof(T)}.");
            }
        }

        public void SetPlayerPref(string key, float value)
        {
            PlayerPrefs.SetFloat(key, value);
        }

        public void SetPlayerPref(string key, int value)
        {
            PlayerPrefs.SetInt(key, value);
        }

        public void SetPlayerPref(string key, string value)
        {
            PlayerPrefs.SetString(key, value);
        }

        public void SetPlayerPref(string key, bool value)
        {
            PlayerPrefs.SetInt(key, value ? 1 : 0);
        }

        /// <summary>
        /// Stores a list of your own [Serializable] class or struct in a ListString variable, in memory.
        /// Read it back with GetValueAsGenericList. Call Save() or SaveAsync() to write it to disk.
        /// </summary>
        /// <exception cref="InvalidOperationException">The list couldn't be serialized.</exception>
        public void SetValueFromGenericList<T>(string name, List<T> value)
        {
            SaveVariable saveVariable = _saveVariableController.GetSaveVariable(name);
            if (saveVariable == null)
            {
                Debug.LogWarning($"SaveVariable with name: {name} not found");
                return;
            }

            SaveVariableUser saveVariableUser = _saveVariableController.GetSaveVariableUser(name);
            if (saveVariableUser == null)
            {
                Debug.LogWarning($"SaveVariableUser with name: {name} not found");
                return;
            }

            try
            {
                List<string> listAsStrings = DataTypeHandler.ConvertGenericListToJsonStringList(value);
                saveVariableUser.Value = DataTypeHandler.ConvertObjectToString(listAsStrings, DataTypeHandler.DataType.ListString);
            }
            catch
            {
                throw new InvalidOperationException($"Could not serialize {saveVariable.Name}. Something went wrong.");
            }
        }

        /// <summary>
        /// Returns a variable's definition (name, collection, type, default value), or null if there is none.
        /// Rebuilds the lookups first, so it always sees the latest definitions. Mostly used by editor tools.
        /// </summary>
        public SaveVariable GetSaveVariable(string name)
        {
            _saveVariableController.InitializeSaveVariablesDictionaries();
            return _saveVariableController.GetSaveVariable(name);
        }

        /// <summary>
        /// Loads the selected save file and merges it with the current variable definitions.
        /// Variables missing from the file get their default value. If there is no file,
        /// every variable gets its default value. Call PrepareSaveFile first.
        /// </summary>
        public void Load()
        {
            _saveVariableController.InitializeSaveVariablesDictionaries();

            List<SaveVariableUser> loaded = null;
            if (_fileDataHandler != null)
            {
                loaded = _fileDataHandler.Deserialize()?.SaveVariablesUser;
            }
            else
            {
                Debug.LogWarning("No save file selected. Call PrepareSaveFile before Load. Using default values.");
            }

            _saveVariableController.MergeLoadedValues(loaded);
            Debug.Log(loaded != null ? "Data loaded from disk" : "No save data loaded. Using default values.");
        }

        /// <summary>
        /// Writes the player's current values to the selected save file. Does nothing if
        /// PrepareSaveFile hasn't been called. The write is crash-safe and keeps the previous save as a backup.
        /// </summary>
        public void Save()
        {
            Save(_saveVariableController.SaveVariablesUser);
        }

        /// <summary>
        /// Writes the given values to the selected save file. Most code should call Save() instead.
        /// </summary>
        public void Save(List<SaveVariableUser> data)
        {
            if (_fileDataHandler == null) return;

            if (_fileDataHandler.Serialize(data))
            {
                Debug.Log("Data saved to disk");
            }
        }

        /// <summary>
        /// Like Save(), but the file is written without blocking the main thread.
        /// The values are captured when you call it, so changes made while it runs aren't included.
        /// </summary>
        public async Task SaveAsync()
        {
            await SaveAsync(_saveVariableController.SaveVariablesUser);
        }

        /// <summary>
        /// Like Save(List), but the file is written without blocking the main thread.
        /// </summary>
        public async Task SaveAsync(List<SaveVariableUser> data)
        {
            if (_fileDataHandler == null) return;

            if (await _fileDataHandler.SerializeAsync(data))
            {
                Debug.Log("Data saved to disk");
            }
        }

        /// <summary>
        /// Deletes the selected save file, its backup and any leftover temp file.
        /// Values in memory are not changed. Call PrepareSaveFile first.
        /// </summary>
        public void DeleteSaveFile()
        {
            _fileDataHandler.DeleteFileFromPersistentDataPath();
        }
    }
}
