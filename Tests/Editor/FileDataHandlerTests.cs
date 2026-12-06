using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Noys.Save.Tests
{
    /// <summary>
    /// Checks that save files are written safely and always load back, in both plain and compressed mode.
    /// Each test uses its own temporary folder, deleted afterwards, so real saves are never touched.
    /// </summary>
    public class FileDataHandlerTests
    {
        private const string FileName = "test.ns";

        // The error FileDataHandler logs when a file can't be read. A logged error fails a test
        // unless the test says it expects it.
        private static readonly Regex LoadError = new Regex("load data from file|empty or damaged");

        private string _dir;

        private string MainPath => Path.Combine(_dir, FileName);
        private string BackupPath => MainPath + ".bak";
        private string TempPath => MainPath + ".tmp";

        [SetUp]
        public void SetUp()
        {
            _dir = Path.Combine(Path.GetTempPath(), "NoysSaveTests_" + Guid.NewGuid().ToString("N"));
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_dir))
            {
                Directory.Delete(_dir, true);
            }
        }

        private FileDataHandler Handler(bool compress)
        {
            return new FileDataHandler(_dir, FileName, compress);
        }

        private static List<SaveVariableUser> Data(params string[] values)
        {
            // Fixed GUIDs, so values from different saves can be compared.
            return values.Select((value, i) => new SaveVariableUser
            {
                GuidAsString = new Guid(i + 1, 0, 0, new byte[8]).ToString(),
                Value = value,
            }).ToList();
        }

        private static void AssertSameData(List<SaveVariableUser> expected, SaveVariableUserContainer loaded)
        {
            Assert.IsNotNull(loaded, "Nothing was loaded.");
            Assert.AreEqual(expected.Count, loaded.SaveVariablesUser.Count);
            for (int i = 0; i < expected.Count; i++)
            {
                Assert.AreEqual(expected[i].GuidAsString, loaded.SaveVariablesUser[i].GuidAsString);
                Assert.AreEqual(expected[i].Value, loaded.SaveVariablesUser[i].Value);
            }
        }

        // ---- Saving and loading ----

        [TestCase(false)]
        [TestCase(true)]
        public void SaveThenLoad_GivesBackTheSameData(bool compress)
        {
            List<SaveVariableUser> data = Data("250", "Ana", "{\"Items\":[\"a|b\",\"c\"]}", "日本語");

            Assert.IsTrue(Handler(compress).Serialize(data));

            AssertSameData(data, Handler(compress).Deserialize());
        }

        [TestCase(false)]
        [TestCase(true)]
        public void SaveAsync_GivesTheSameResultAsSave(bool compress)
        {
            List<SaveVariableUser> data = Data("250", "Ana");

            // SaveAsync never needs the main thread to finish, so waiting for it here is safe.
            Assert.IsTrue(Handler(compress).SerializeAsync(data).GetAwaiter().GetResult());

            AssertSameData(data, Handler(compress).Deserialize());
        }

        [Test]
        public void EmptyData_SavesAndLoads()
        {
            List<SaveVariableUser> data = new List<SaveVariableUser>();

            Assert.IsTrue(Handler(false).Serialize(data));

            AssertSameData(data, Handler(false).Deserialize());
        }

        [Test]
        public void SaveCreatesTheFolderIfNeeded()
        {
            Assert.IsFalse(Directory.Exists(_dir));

            Assert.IsTrue(Handler(false).Serialize(Data("1")));

            Assert.IsTrue(File.Exists(MainPath));
        }

        [Test]
        public void NoFile_LoadsNothing()
        {
            Assert.IsNull(Handler(false).Deserialize());
        }

        // ---- The two file modes ----

        [Test]
        public void PlainMode_WritesReadableJson()
        {
            Handler(false).Serialize(Data("250"));

            string text = File.ReadAllText(MainPath);
            StringAssert.StartsWith("{", text);
            StringAssert.Contains("250", text);
        }

        [Test]
        public void CompressedMode_WritesGZip()
        {
            Handler(true).Serialize(Data("250"));

            byte[] bytes = File.ReadAllBytes(MainPath);
            Assert.AreEqual(0x1F, bytes[0]);
            Assert.AreEqual(0x8B, bytes[1]);
        }

        [TestCase(true, false)]
        [TestCase(false, true)]
        public void FileLoads_WhateverTheCurrentSetting(bool savedCompressed, bool loadCompressed)
        {
            List<SaveVariableUser> data = Data("250", "Ana");
            Handler(savedCompressed).Serialize(data);

            AssertSameData(data, Handler(loadCompressed).Deserialize());
        }

        [Test]
        public void PlainFileSavedByATextEditorWithABom_StillLoads()
        {
            List<SaveVariableUser> data = Data("250");
            Handler(false).Serialize(data);

            // Rewrite the file the way Notepad and other editors often do: with a byte order mark.
            string json = File.ReadAllText(MainPath);
            File.WriteAllText(MainPath, json, new UTF8Encoding(true));

            AssertSameData(data, Handler(false).Deserialize());
        }

        // ---- Crash safety ----

        [Test]
        public void Save_LeavesNoTempFile()
        {
            Handler(false).Serialize(Data("1"));
            Handler(false).Serialize(Data("2"));

            Assert.IsFalse(File.Exists(TempPath));
        }

        [Test]
        public void SecondSave_KeepsThePreviousSaveAsTheBackup()
        {
            List<SaveVariableUser> first = Data("first");
            List<SaveVariableUser> second = Data("second");

            Handler(false).Serialize(first);
            Assert.IsFalse(File.Exists(BackupPath), "The first save has nothing to back up.");

            Handler(false).Serialize(second);

            AssertSameData(second, Handler(false).Deserialize());
            AssertSameData(first, new FileDataHandler(_dir, FileName + ".bak", false).Deserialize());
        }

        [TestCase(false)]
        [TestCase(true)]
        public void DamagedMainFile_LoadsTheBackup(bool compress)
        {
            List<SaveVariableUser> first = Data("first");
            Handler(compress).Serialize(first);
            Handler(compress).Serialize(Data("second"));

            // Simulate a crash in the middle of writing: the main file is cut in half.
            byte[] bytes = File.ReadAllBytes(MainPath);
            File.WriteAllBytes(MainPath, bytes.Take(bytes.Length / 2).ToArray());

            LogAssert.Expect(LogType.Error, LoadError);
            AssertSameData(first, Handler(compress).Deserialize());
        }

        [Test]
        public void MissingMainFile_LoadsTheBackup()
        {
            List<SaveVariableUser> first = Data("first");
            Handler(false).Serialize(first);
            Handler(false).Serialize(Data("second"));

            File.Delete(MainPath);

            AssertSameData(first, Handler(false).Deserialize());
        }

        [Test]
        public void MainFileAndBackupBothDamaged_LoadsNothing()
        {
            Directory.CreateDirectory(_dir);
            File.WriteAllText(MainPath, "this is not json {{{");
            File.WriteAllText(BackupPath, "");

            LogAssert.Expect(LogType.Error, LoadError);
            LogAssert.Expect(LogType.Error, LoadError);
            Assert.IsNull(Handler(false).Deserialize());
        }

        [Test]
        public void ManySavesAtOnce_AllSucceedAndLeaveAValidFile()
        {
            // A Save() and several SaveAsync() at the same time must not break each other.
            List<Task<bool>> saves = new List<Task<bool>>();
            for (int i = 0; i < 5; i++)
            {
                saves.Add(Handler(false).SerializeAsync(Data("async " + i)));
            }
            bool syncResult = Handler(false).Serialize(Data("sync"));
            Task.WaitAll(saves.ToArray());

            Assert.IsTrue(syncResult);
            Assert.IsTrue(saves.All(t => t.Result));
            Assert.IsFalse(File.Exists(TempPath));

            SaveVariableUserContainer loaded = Handler(false).Deserialize();
            Assert.IsNotNull(loaded);
            Assert.AreEqual(1, loaded.SaveVariablesUser.Count);
        }

        // ---- Deleting ----

        [Test]
        public void Delete_RemovesTheFileTheBackupAndAnyTempFile()
        {
            Handler(false).Serialize(Data("1"));
            Handler(false).Serialize(Data("2"));
            File.WriteAllText(TempPath, "left over");

            Handler(false).DeleteFileFromPersistentDataPath();

            Assert.IsFalse(File.Exists(MainPath));
            Assert.IsFalse(File.Exists(BackupPath));
            Assert.IsFalse(File.Exists(TempPath));
        }
    }
}
