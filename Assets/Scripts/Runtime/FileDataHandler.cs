using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Noys.Save
{
    /// <summary>
    /// Reads and writes one save file.
    /// Writes are safe against crashes: the data is written to a temp file first, then swapped in,
    /// and the previous save is kept as a backup. If the main file is missing or damaged,
    /// loading falls back to the backup.
    /// </summary>
    public class FileDataHandler
    {
        private const string TempExtension = ".tmp";
        private const string BackupExtension = ".bak";

        // One write at a time, for every save file. Without this, a Save() and a SaveAsync()
        // running together would both write the same temp file.
        private static readonly SemaphoreSlim _writeLock = new SemaphoreSlim(1, 1);

        private string _dataDirPath;
        private string _dataFileName;
        private bool _useEncryption;
        private readonly string encryptionCodeWord = "" +
            "Hypersuperextraterramegamicroultrainfraantineoneuromultichronotransmogrificationopolis";

        private string FullPath => Path.Combine(_dataDirPath, _dataFileName);
        private string TempPath => FullPath + TempExtension;
        private string BackupPath => FullPath + BackupExtension;

        public FileDataHandler(string dataDirPath, string dataFileName, bool useEncryption)
        {
            _dataDirPath = dataDirPath;
            _dataFileName = dataFileName;
            _useEncryption = useEncryption;
        }

        /// <summary>
        /// Loads the save file. If it is missing or damaged, loads the backup instead.
        /// Returns null if neither can be read.
        /// </summary>
        public SaveVariableUserContainer Deserialize()
        {
            SaveVariableUserContainer data = TryLoad(FullPath);
            if (data != null)
            {
                return data;
            }

            if (File.Exists(BackupPath))
            {
                Debug.LogWarning("Could not load save file: " + FullPath + "\nLoading the backup instead.");
                data = TryLoad(BackupPath);
                if (data != null)
                {
                    return data;
                }
            }

            if (!File.Exists(FullPath) && !File.Exists(BackupPath))
            {
                Debug.LogWarning("Save file does not exist.");
            }

            return null;
        }

        private SaveVariableUserContainer TryLoad(string path)
        {
            if (!File.Exists(path))
            {
                return null;
            }

            try
            {
                string dataToLoad = "";

                using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read))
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

                // A half-written file is broken JSON, so FromJson throws and we end up in the catch.
                SaveVariableUserContainer loadedData =
                    JsonUtility.FromJson<SaveVariableUserContainer>(dataToLoad);

                if (loadedData == null || loadedData.SaveVariablesUser == null)
                {
                    Debug.LogError("Save file is empty or damaged: " + path);
                    return null;
                }

                return loadedData;
            }
            catch (Exception e)
            {
                Debug.LogError("Error occured when trying to load data from file: " + path + "\n" + e);
                return null;
            }
        }

        /// <summary>
        /// Saves the data. Returns true if the file was written.
        /// </summary>
        public bool Serialize(List<SaveVariableUser> data)
        {
            _writeLock.Wait();
            try
            {
                string dataToStore = BuildFileContent(data);
                Directory.CreateDirectory(_dataDirPath);

                using (FileStream stream = new FileStream(TempPath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    using (StreamWriter writer = new StreamWriter(stream))
                    {
                        writer.Write(dataToStore);
                        writer.Flush();
                        // Make sure the data is on the disk, not just in memory, before we swap files.
                        stream.Flush(true);
                    }
                }

                ReplaceMainFileWithTemp();
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError("Error ocurred when trying to save data to file: " + FullPath + "\n" + e);
                return false;
            }
            finally
            {
                _writeLock.Release();
            }
        }

        /// <summary>
        /// Saves the data without blocking the main thread while writing. Returns true if the file was written.
        /// </summary>
        public async Task<bool> SerializeAsync(List<SaveVariableUser> data)
        {
            // Build the content now, on the caller's thread, so the data can't change while we write it.
            string dataToStore;
            try
            {
                dataToStore = BuildFileContent(data);
            }
            catch (Exception e)
            {
                Debug.LogError("Error ocurred when trying to save data to file: " + FullPath + "\n" + e);
                return false;
            }

            // ConfigureAwait(false): the rest runs off the main thread, so a Save() waiting
            // for the lock on the main thread can't block this write from finishing.
            await _writeLock.WaitAsync().ConfigureAwait(false);
            try
            {
                Directory.CreateDirectory(_dataDirPath);

                using (FileStream stream = new FileStream(TempPath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    using (StreamWriter writer = new StreamWriter(stream))
                    {
                        await writer.WriteAsync(dataToStore).ConfigureAwait(false);
                        await writer.FlushAsync().ConfigureAwait(false);
                        stream.Flush(true);
                    }
                }

                ReplaceMainFileWithTemp();
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError("Error ocurred when trying to save data to file: " + FullPath + "\n" + e);
                return false;
            }
            finally
            {
                _writeLock.Release();
            }
        }

        private string BuildFileContent(List<SaveVariableUser> data)
        {
            SaveVariableUserContainer container = new();
            container.SaveVariablesUser = data;
            string dataToStore = JsonUtility.ToJson(container, true);

            if (_useEncryption)
            {
                dataToStore = EncryptDecrypt(dataToStore);
            }

            return dataToStore;
        }

        // Swaps the finished temp file in. The current save becomes the backup.
        private void ReplaceMainFileWithTemp()
        {
            if (!File.Exists(FullPath))
            {
                File.Move(TempPath, FullPath);
                return;
            }

            try
            {
                // One operation: main -> backup, temp -> main.
                File.Replace(TempPath, FullPath, BackupPath);
            }
            catch (Exception e)
            {
                // File.Replace is not supported on every platform. Do the same in three steps.
                // If we crash between them, the backup is still there.
                Debug.LogWarning("File.Replace failed, using copy and move instead.\n" + e.Message);
                if (File.Exists(FullPath))
                {
                    File.Copy(FullPath, BackupPath, true);
                    File.Delete(FullPath);
                }
                File.Move(TempPath, FullPath);
            }
        }

        // very simple implementation of XOR encryption
        private string EncryptDecrypt(string data)
        {
            string modifiedData = "";
            for (int i = 0; i < data.Length; i++)
            {
                modifiedData += (char)(data[i] ^ encryptionCodeWord[i % encryptionCodeWord.Length]);
            }

            return modifiedData;
        }

        /// <summary>
        /// Deletes the save file, its backup and any leftover temp file.
        /// </summary>
        public void DeleteFileFromPersistentDataPath()
        {
            _writeLock.Wait();
            try
            {
                bool deletedAny = false;
                foreach (string path in new[] { FullPath, BackupPath, TempPath })
                {
                    if (File.Exists(path))
                    {
                        File.Delete(path);
                        deletedAny = true;
                    }
                }

                if (deletedAny)
                {
                    Debug.Log($"File '{_dataFileName}' and its backup deleted successfully from {_dataDirPath}.");
                }
                else
                {
                    Debug.LogWarning($"File '{_dataFileName}' does not exist in {_dataDirPath}.");
                }
            }
            finally
            {
                _writeLock.Release();
            }
        }
    }
}
