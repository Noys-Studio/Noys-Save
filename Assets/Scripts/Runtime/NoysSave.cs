using Noys.Save;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Noys.Save
{
    public class NoysSave
    {
        private string _saveVariablesPath = "NoysSave/SaveVariables";
        private string _saveFileName = "sf.ns";
        private bool _useEncryption = false;

        // Static instance to hold the singleton
        private static NoysSave _instance;
        private static FileDataHandler _fileDataHandler;

        private Dictionary<string, SaveVariableBase> _saveVariables;

        // Public accessor for the instance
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

        // Private constructor to prevent external instantiation
        private NoysSave()
        {
            // TODO Configuration to create all ScriptableObjects from a SaveVariables.asset file

            _fileDataHandler = new FileDataHandler(Application.persistentDataPath, _saveFileName, _useEncryption);

            _saveVariables = new Dictionary<string, SaveVariableBase>();
            SaveVariableBase[] saveVariables = Resources.LoadAll<SaveVariableBase>(_saveVariablesPath);

            // Iterate through the loaded SaveVariables and print their names
            foreach (SaveVariableBase saveVariable in saveVariables)
            {
                _saveVariables.Add(saveVariable.Name, saveVariable);
            }
        }

        public T Get<T>(string key)
        {
            SaveVariableBase saveVariableBase = _saveVariables[key];
            if (saveVariableBase == null)
            {
                throw new InvalidOperationException($"No SaveVariable found with name {key}");
            }

            Type type = Type.GetType(saveVariableBase.TypeAsString);
            if (type == typeof(T))
            {
                return (T)saveVariableBase.GetValue();
            }

            throw new InvalidOperationException($"Type of SaveVariable {saveVariableBase.TypeAsString}" +
                $" does not match T {typeof(T)}");
        }

        public SaveVariableBase GetSaveVariableBase(string key)
        {
            return _saveVariables[key];
        }

        public void Set(string key, object value)
        {
            SaveVariableBase saveVariableBase = _saveVariables[key];
            Type type = Type.GetType(saveVariableBase.TypeAsString);

            if (type == value.GetType())
            {
                saveVariableBase.SetValue(value);
                return;
            }

            throw new InvalidOperationException($"Type of SaveVariable {saveVariableBase.TypeAsString}" +
                $" does not match value {value.GetType()}");
        }

        public void Load()
        {
            Dictionary<string, SimplifiedSaveVariableObject> loadedData = _fileDataHandler.Load();
            Debug.Log(loadedData.Count);

            Debug.Log(loadedData["Int"].Value);

            Debug.Log("Data loaded from disk");
        }

        public void Save()
        {
            _fileDataHandler.Save(_saveVariables);

            Debug.Log("Data saved to disk");
        }
    }
}
