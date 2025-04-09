using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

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

        public SaveVariableUserContainer Deserialize()
        {
            string fullPath = Path.Combine(_dataDirPath, _dataFileName);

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

                    SaveVariableUserContainer loadedData =
                        JsonUtility.FromJson<SaveVariableUserContainer>(dataToLoad);
                    return loadedData;
                }
                catch (Exception e)
                {
                    Debug.LogError("Error occured when trying to load data from file: " + fullPath + "\n" + e);
                }
            }
            else
            {
                Debug.LogWarning("Save file does not exist.");
            }

            return null;
        }

        public void Serialize(List<SaveVariableUser> data)
        {
            string fullPath = Path.Combine(_dataDirPath, _dataFileName);

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

                SaveVariableUserContainer container = new();
                container.SaveVariablesUser = data;
                string dataToStore = JsonUtility.ToJson(container, true);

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

        public async Task SerializeAsync(List<SaveVariableUser> data)
        {
            string fullPath = Path.Combine(_dataDirPath, _dataFileName);

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

                SaveVariableUserContainer container = new();
                container.SaveVariablesUser = data;
                string dataToStore = JsonUtility.ToJson(container, true);

                if (_useEncryption)
                {
                    dataToStore = EncryptDecrypt(dataToStore);
                }

                using (FileStream stream = new FileStream(fullPath, FileMode.Create))
                {
                    using (StreamWriter writer = new StreamWriter(stream))
                    {
                        await writer.WriteAsync(dataToStore);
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

        public void DeleteFileFromPersistentDataPath()
        {
            // Construct the full file path in the persistent data folder
            string filePath = Path.Combine(Application.persistentDataPath, _dataFileName);

            // Check if the file exists
            if (File.Exists(filePath))
            {
                // Delete the file
                File.Delete(filePath);
                Debug.Log($"File '{_dataFileName}' deleted successfully from persistent data path.");
            }
            else
            {
                Debug.LogWarning($"File '{_dataFileName}' does not exist in the persistent data path.");
            }
        }
    }
}