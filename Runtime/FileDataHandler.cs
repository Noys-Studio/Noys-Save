using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

// Started from FileDataHandler.cs in "save-load-system" by Trever Mock (Shaped by Rain Studios),
// https://github.com/shapedbyrainstudios/save-load-system
// Copyright (c) 2023 Shaped by Rain Studios. Used under the MIT License (see THIRD-PARTY-NOTICES.md).
// Since heavily changed: crash-safe writes with a backup file, a write lock, async saving,
// and plain JSON / GZip modes in place of the original XOR obfuscation.

namespace Noys.Save
{
    /// <summary>
    /// Reads and writes one save file.
    /// Writes are safe against crashes: the data is written to a temp file first, then swapped in,
    /// and the previous save is kept as a backup. If the main file is missing or damaged,
    /// loading falls back to the backup.
    ///
    /// The file is either plain JSON (easy to read and debug) or GZip-compressed JSON (smaller, and not
    /// readable in a text editor). Compression is obfuscation, not security: anyone can decompress it.
    /// Loading detects the format by itself, so files in either format always load.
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
        private bool _compress;

        private string FullPath => Path.Combine(_dataDirPath, _dataFileName);
        private string TempPath => FullPath + TempExtension;
        private string BackupPath => FullPath + BackupExtension;

        /// <param name="compress">True to write GZip-compressed files, false to write plain JSON.</param>
        public FileDataHandler(string dataDirPath, string dataFileName, bool compress)
        {
            _dataDirPath = dataDirPath;
            _dataFileName = dataFileName;
            _compress = compress;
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
                string dataToLoad = DecodeFileContent(File.ReadAllBytes(path));

                // A half-written file fails to decompress or is broken JSON, so we end up in the catch.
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
                byte[] dataToStore = BuildFileContent(data);
                Directory.CreateDirectory(_dataDirPath);

                using (FileStream stream = new FileStream(TempPath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    stream.Write(dataToStore, 0, dataToStore.Length);
                    // Make sure the data is on the disk, not just in memory, before we swap files.
                    stream.Flush(true);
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
            byte[] dataToStore;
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
                    await stream.WriteAsync(dataToStore, 0, dataToStore.Length).ConfigureAwait(false);
                    stream.Flush(true);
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

        private byte[] BuildFileContent(List<SaveVariableUser> data)
        {
            SaveVariableUserContainer container = new();
            container.SaveVariablesUser = data;
            // Indented JSON when plain, so it's easy to read. No need for it when compressed.
            string json = JsonUtility.ToJson(container, !_compress);
            byte[] bytes = Encoding.UTF8.GetBytes(json);

            return _compress ? Compress(bytes) : bytes;
        }

        // Turns the file's bytes back into JSON, whichever format the file was written in.
        private static string DecodeFileContent(byte[] bytes)
        {
            // Every GZip file starts with the bytes 1F 8B. JSON never does.
            if (bytes.Length >= 2 && bytes[0] == 0x1F && bytes[1] == 0x8B)
            {
                bytes = Decompress(bytes);
            }

            // Skip a UTF-8 byte order mark, in case the file was edited and saved by a text editor.
            int start = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF ? 3 : 0;
            return Encoding.UTF8.GetString(bytes, start, bytes.Length - start);
        }

        private static byte[] Compress(byte[] bytes)
        {
            using (MemoryStream output = new MemoryStream())
            {
                using (GZipStream gzip = new GZipStream(output, System.IO.Compression.CompressionLevel.Optimal, true))
                {
                    gzip.Write(bytes, 0, bytes.Length);
                }
                // The GZip stream must be closed first, so it finishes writing.
                return output.ToArray();
            }
        }

        private static byte[] Decompress(byte[] bytes)
        {
            using (MemoryStream input = new MemoryStream(bytes))
            using (GZipStream gzip = new GZipStream(input, CompressionMode.Decompress))
            using (MemoryStream output = new MemoryStream())
            {
                gzip.CopyTo(output);
                return output.ToArray();
            }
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
