using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;
using System.Linq;

namespace Noys.Save
{
    public class FileDataHandler
    {
        private string _dataDirPath;
        private string _dataFileName;
        private bool _useEncryption;
        private readonly string encryptionCodeWord = "" +
            "Hypersuperextraterramegamicroultrainfraantineoneuromultichronotransmogrificationopolis";

        public FileDataHandler(string dataDirPath, string dataFileName, bool useEncryption)
        {
            _dataDirPath = dataDirPath;
            _dataFileName = dataFileName;
            _useEncryption = useEncryption;
        }

        public Dictionary<string, SimplifiedSaveVariableObject> Load()
        {
            string fullPath = Path.Combine(_dataDirPath, _dataFileName);

            Dictionary<string, SimplifiedSaveVariableObject> data = new();

            if (File.Exists(fullPath))
            {
                try
                {
                    string dataToLoad = "";

                    using (FileStream stream = new FileStream(fullPath, FileMode.Open))
                    {
                        using (StreamReader reader = new StreamReader(stream))
                        {
                            dataToLoad = reader.ReadToEnd();
                        }
                    }

                    if (_useEncryption)
                    {
                        dataToLoad = EncryptDecrypt(dataToLoad);
                    }

                    SerializableDictionary<string, string> firstDeserialization =
                        JsonUtility.FromJson<SerializableDictionary<string, string>>(dataToLoad);
                    foreach (var kvp in firstDeserialization)
                    {
                        SaveVariableBase saveVariableBase = NoysSave.Instance.GetSaveVariableBase(kvp.Key);
                        Type t = saveVariableBase.CastType();

                        if (t ==  typeof(int))
                        {

                        }
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError("Error occured when trying to load data from file: " + fullPath + "\n" + e);
                }
            }

            return data;
        }

        public void Save(Dictionary<string, SaveVariableBase> data)
        {
            string fullPath = Path.Combine(_dataDirPath, _dataFileName);

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

                SerializableDictionary<string, string> serializableData = new();
                
                foreach (var kvp in data)
                {
                    string type = kvp.Value.TypeAsString;

                    if (Type.GetType(type) == typeof(int))
                    {
                        serializableData[kvp.Key] = JsonUtility.ToJson(new SimplifiedSaveVariableInt()
                        {
                            Value = (int)kvp.Value.GetValue()
                        });
                    }
                    else if (Type.GetType(type) == typeof(float))
                    {
                        serializableData[kvp.Key] = JsonUtility.ToJson(new SimplifiedSaveVariableFloat()
                        {
                            Value = (float)kvp.Value.GetValue()
                        });
                    }
                    else if (Type.GetType(type) == typeof(double))
                    {
                        serializableData[kvp.Key] = JsonUtility.ToJson(new SimplifiedSaveVariableDouble()
                        {
                            Value = (double)kvp.Value.GetValue()
                        });
                    }
                    else if (Type.GetType(type) == typeof(bool))
                    {
                        serializableData[kvp.Key] = JsonUtility.ToJson(new SimplifiedSaveVariableBool()
                        {
                            Value = (bool)kvp.Value.GetValue()
                        });
                    }
                    else if (Type.GetType(type) == typeof(string))
                    {
                        serializableData[kvp.Key] = JsonUtility.ToJson(new SimplifiedSaveVariableString()
                        {
                            Value = (string)kvp.Value.GetValue()
                        });
                    }
                    else if (Type.GetType(type) == typeof(List<int>))
                    {
                        serializableData[kvp.Key] = JsonUtility.ToJson(new SimplifiedSaveVariableListInt()
                        {
                            Value = (List<int>)kvp.Value.GetValue()
                        });
                    }
                    else if (Type.GetType(type) == typeof(DateTime))
                    {
                        serializableData[kvp.Key] = JsonUtility.ToJson(new SimplifiedSaveVariableDateTime()
                        {
                            Value = (DateTime)kvp.Value.GetValue()
                        });
                    }
                    else
                    {
                        Debug.LogWarning($"Unhandled type: {kvp.Value.TypeAsString}");
                    }
                }

                string dataToStore = JsonUtility.ToJson(serializableData, true);

                if (_useEncryption)
                {
                    dataToStore = EncryptDecrypt(dataToStore);
                }

                using (FileStream stream = new FileStream(fullPath, FileMode.Create))
                {
                    using (StreamWriter writer = new StreamWriter(stream))
                    {
                        writer.Write(dataToStore);
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError("Error ocurred when trying to save data to file: " + fullPath + "\n" + e);
            }
        }

        // very siple implementation of XOR encryption
        private string EncryptDecrypt(string data)
        {
            string modifiedData = "";
            for (int i = 0; i < data.Length; i++)
            {
                modifiedData += (char)(data[i] ^ encryptionCodeWord[i % encryptionCodeWord.Length]);
            }

            return modifiedData;
        }
    }

    public class SimplifiedSaveVariable<T>
    {
        public T Value;
    }

    [Serializable]
    public class SimplifiedSaveVariableObject: SimplifiedSaveVariable<object> { }

    [Serializable]
    internal class SimplifiedSaveVariableInt : SimplifiedSaveVariable<int> { }

    [Serializable]
    internal class SimplifiedSaveVariableFloat : SimplifiedSaveVariable<float> { }

    [Serializable]
    internal class SimplifiedSaveVariableDouble : SimplifiedSaveVariable<double> { }

    [Serializable]
    internal class SimplifiedSaveVariableBool : SimplifiedSaveVariable<bool> { }

    [Serializable]
    internal class SimplifiedSaveVariableString : SimplifiedSaveVariable<string> { }

    [Serializable]
    internal class SimplifiedSaveVariableListInt : SimplifiedSaveVariable<List<int>> { }

    [Serializable]
    internal class SimplifiedSaveVariableDateTime : SimplifiedSaveVariable<DateTime> { }

    public class ValueWrapper<T>
    {
        public T Value { get; set; }
    }
}
