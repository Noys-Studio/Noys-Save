using Noys.Save;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro.EditorUtilities;
using UnityEditor;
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
        private static SaveVariableController _saveVariableController;
        private static FileDataHandler _fileDataHandler;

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

        public SaveVariableController SaveVariableController => _saveVariableController;

        // Private constructor to prevent external instantiation
        private NoysSave()
        {
            _fileDataHandler = new FileDataHandler(Application.persistentDataPath, _saveFileName, _useEncryption);
            _saveVariableController =
                Resources.Load<SaveVariableController>("NoysSave/SaveVariableController");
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
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }

            _saveVariableController.Initialize(_fileDataHandler);
        }

        public T GetValue<T>(string key)
        {
            SaveVariable saveVariable = _saveVariableController.GetSaveVariable(key);
            if (saveVariable == null)
            {
                Debug.LogWarning($"SaveVariable with name: {key} not found dfffddd");
                return default;
            }

            SaveVariableUser saveVariableUser = _saveVariableController.GetSaveVariableUser(key);
            if (saveVariableUser == null)
            {
                Debug.LogWarning($"SaveVariableUser with name: {key} not found");
                return default;
            }

            Type savedType = EnumDataType.GetTypeFromEnum(saveVariable.DataType);
            if (savedType == typeof(T))
            {
                if (String.IsNullOrEmpty(saveVariableUser.Value))
                {
                    Debug.LogWarning($"You are trying to access SaveVariableUser {key}, " +
                        $"but the Value is empty");
                    return default;
                }
                return (T)Convert.ChangeType(saveVariableUser.Value, typeof(T));
            }
            else
            {
                throw new InvalidOperationException($"SaveVariable {saveVariable.Name}" +
                    $"is not of type {typeof(T)}.");
            } 
        }

        public void SetValue<T>(string key, T value)
        {
            SaveVariable saveVariable = _saveVariableController.GetSaveVariable(key);
            if (saveVariable == null)
            {
                Debug.LogWarning($"SaveVariable with name: {key} not found");
                return;
            }

            SaveVariableUser saveVariableUser = _saveVariableController.GetSaveVariableUser(key);
            if (saveVariableUser == null)
            {
                Debug.LogWarning($"SaveVariableUser with name: {key} not found");
                return;
            }

            Type savedType = EnumDataType.GetTypeFromEnum(saveVariable.DataType);
            if (savedType == typeof(T))
            {
                saveVariableUser.Value = value.ToString();
            }
            else
            {
                throw new InvalidOperationException($"SaveVariable {saveVariable.Name}" +
                    $"is not of type {typeof(T)}.");
            }
        }

        public void Load()
        {
            _saveVariableController.SaveVariablesUser = _fileDataHandler.Deserialize().SaveVariablesUser;
            Debug.Log("Data loaded from disk");
        }

        public void Save()
        {
            _fileDataHandler.Serialize(_saveVariableController.SaveVariablesUser);
            Debug.Log("Data saved to disk");
        }
    }
}
