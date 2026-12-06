using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Noys.Save.Tests
{
    /// <summary>
    /// Loading a save matches the saved values to the variable definitions by GUID.
    /// These tests check that game updates (variables added, deleted or reordered) keep saves working.
    /// Each test uses its own controller in memory, so the project's real variables are never touched.
    /// </summary>
    public class MergeTests
    {
        private SaveVariableController _controller;
        private SaveVariable _money;
        private SaveVariable _name;
        private SaveVariable _level;

        [SetUp]
        public void SetUp()
        {
            _controller = ScriptableObject.CreateInstance<SaveVariableController>();
            _money = AddVariable("Money", DataTypeHandler.DataType.Int, "100");
            _name = AddVariable("PlayerName", DataTypeHandler.DataType.String, "Player");
            _level = AddVariable("Level", DataTypeHandler.DataType.Int, "1");
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(_controller);
        }

        private SaveVariable AddVariable(string name, DataTypeHandler.DataType dataType, string defaultValue)
        {
            SaveVariable sv = new SaveVariable
            {
                GuidAsString = Guid.NewGuid().ToString(),
                Collection = "Tests",
                Name = name,
                Description = "",
                DataType = dataType,
                DefaultValue = defaultValue,
            };
            _controller.AddSaveVariable(sv);
            return sv;
        }

        private static SaveVariableUser Saved(SaveVariable sv, string value)
        {
            return new SaveVariableUser { GuidAsString = sv.GuidAsString, Value = value };
        }

        private string ValueOf(string name)
        {
            SaveVariableUser svu = _controller.GetSaveVariableUser(name);
            Assert.IsNotNull(svu, $"No value found for '{name}'.");
            return svu.Value;
        }

        // ---- Loading ----

        [Test]
        public void NoSaveFile_GivesEveryVariableItsDefault()
        {
            _controller.MergeLoadedValues(null);

            Assert.AreEqual("100", ValueOf("Money"));
            Assert.AreEqual("Player", ValueOf("PlayerName"));
            Assert.AreEqual("1", ValueOf("Level"));
        }

        [Test]
        public void SavedValues_AreUsed()
        {
            _controller.MergeLoadedValues(new List<SaveVariableUser>
            {
                Saved(_money, "250"), Saved(_name, "Ana"), Saved(_level, "7"),
            });

            Assert.AreEqual("250", ValueOf("Money"));
            Assert.AreEqual("Ana", ValueOf("PlayerName"));
            Assert.AreEqual("7", ValueOf("Level"));
        }

        [Test]
        public void VariableAddedAfterTheSave_GetsItsDefault()
        {
            // The save was made before "Level" existed.
            _controller.MergeLoadedValues(new List<SaveVariableUser> { Saved(_money, "250"), Saved(_name, "Ana") });

            Assert.AreEqual("250", ValueOf("Money"));
            Assert.AreEqual("1", ValueOf("Level"));
        }

        [Test]
        public void ValueOfADeletedVariable_IsDropped()
        {
            SaveVariableUser removed = new SaveVariableUser { GuidAsString = Guid.NewGuid().ToString(), Value = "old" };

            _controller.MergeLoadedValues(new List<SaveVariableUser>
            {
                Saved(_money, "250"), removed, Saved(_name, "Ana"), Saved(_level, "7"),
            });

            Assert.AreEqual(3, _controller.SaveVariablesUser.Count);
            Assert.IsFalse(_controller.SaveVariablesUser.Any(svu => svu.GuidAsString == removed.GuidAsString));
        }

        [Test]
        public void OrderInTheFile_DoesNotMatter()
        {
            _controller.MergeLoadedValues(new List<SaveVariableUser>
            {
                Saved(_level, "7"), Saved(_name, "Ana"), Saved(_money, "250"),
            });

            Assert.AreEqual("250", ValueOf("Money"));
            Assert.AreEqual("Ana", ValueOf("PlayerName"));
            Assert.AreEqual("7", ValueOf("Level"));
        }

        [Test]
        public void ValuesFollowTheDefinitionOrder()
        {
            _controller.MergeLoadedValues(new List<SaveVariableUser> { Saved(_level, "7"), Saved(_money, "250") });

            CollectionAssert.AreEqual(
                new[] { _money.GuidAsString, _name.GuidAsString, _level.GuidAsString },
                _controller.SaveVariablesUser.Select(svu => svu.GuidAsString).ToArray());
        }

        [Test]
        public void BrokenEntries_AreSkipped()
        {
            _controller.MergeLoadedValues(new List<SaveVariableUser>
            {
                null,
                new SaveVariableUser { GuidAsString = "not-a-guid", Value = "x" },
                new SaveVariableUser { GuidAsString = null, Value = "y" },
                Saved(_money, "250"),
            });

            Assert.AreEqual(3, _controller.SaveVariablesUser.Count);
            Assert.AreEqual("250", ValueOf("Money"));
            Assert.AreEqual("Player", ValueOf("PlayerName"));
        }

        [Test]
        public void SameGuidTwice_FirstValueWins()
        {
            _controller.MergeLoadedValues(new List<SaveVariableUser> { Saved(_money, "250"), Saved(_money, "999") });

            Assert.AreEqual(3, _controller.SaveVariablesUser.Count);
            Assert.AreEqual("250", ValueOf("Money"));
        }

        [Test]
        public void NewGame_ResetsEveryValueToItsDefault()
        {
            _controller.MergeLoadedValues(new List<SaveVariableUser> { Saved(_money, "250") });

            _controller.InitializeSaveVariablesUser();
            _controller.InitializeSaveVariablesUserDictionary();

            Assert.AreEqual("100", ValueOf("Money"));
        }

        // ---- Adding and deleting variables ----

        [Test]
        public void AddingAVariableDuringAGame_GivesItItsDefaultRightAway()
        {
            _controller.MergeLoadedValues(new List<SaveVariableUser> { Saved(_money, "250") });

            AddVariable("Gems", DataTypeHandler.DataType.Int, "5");

            Assert.AreEqual("5", ValueOf("Gems"));
            Assert.AreEqual("250", ValueOf("Money"));
            Assert.IsNotNull(_controller.GetSaveVariable("Gems"));
        }

        [Test]
        public void DeletingAVariable_RemovesItsDefinitionAndValue()
        {
            _controller.MergeLoadedValues(new List<SaveVariableUser>
            {
                Saved(_money, "250"), Saved(_name, "Ana"), Saved(_level, "7"),
            });

            _controller.DeleteVariable("PlayerName");

            Assert.IsNull(_controller.GetSaveVariable("PlayerName"));
            Assert.IsNull(_controller.GetSaveVariableUser("PlayerName"));
            Assert.AreEqual(2, _controller.SaveVariablesUser.Count);
        }

        [Test]
        public void DeletingAVariable_KeepsTheOtherVariablesWorking()
        {
            _controller.MergeLoadedValues(new List<SaveVariableUser>
            {
                Saved(_money, "250"), Saved(_name, "Ana"), Saved(_level, "7"),
            });

            // Deleting the first one shifts the others in the list.
            _controller.DeleteVariable("Money");

            Assert.AreEqual(_name.GuidAsString, _controller.GetSaveVariable("PlayerName").GuidAsString);
            Assert.AreEqual(_level.GuidAsString, _controller.GetSaveVariable("Level").GuidAsString);
            Assert.AreEqual("Ana", ValueOf("PlayerName"));
            Assert.AreEqual("7", ValueOf("Level"));
        }

        [Test]
        public void DeletingAVariableThatDoesNotExist_ChangesNothing()
        {
            _controller.MergeLoadedValues(null);

            _controller.DeleteVariable("DoesNotExist");

            Assert.AreEqual(3, _controller.SaveVariablesUser.Count);
            Assert.IsNotNull(_controller.GetSaveVariable("Money"));
        }

        [Test]
        public void UnknownName_ReturnsNull()
        {
            _controller.MergeLoadedValues(null);

            Assert.IsNull(_controller.GetSaveVariable("DoesNotExist"));
            Assert.IsNull(_controller.GetSaveVariableUser("DoesNotExist"));
        }
    }
}
