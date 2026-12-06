using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using NUnit.Framework;

namespace Noys.Save.Tests
{
    /// <summary>
    /// Every value is stored in the save file as text. These tests check that each type
    /// turns into text and back without changing, whatever language the system uses.
    /// </summary>
    public class DataTypeHandlerTests
    {
        [Serializable]
        public class TestItem
        {
            public string Name;
            public int Amount;
            public float Price;
            public List<string> Tags;
        }

        private CultureInfo _originalCulture;

        [SetUp]
        public void SetUp()
        {
            _originalCulture = Thread.CurrentThread.CurrentCulture;
        }

        [TearDown]
        public void TearDown()
        {
            Thread.CurrentThread.CurrentCulture = _originalCulture;
        }

        private static T RoundTrip<T>(T value, DataTypeHandler.DataType dataType)
        {
            string text = DataTypeHandler.ConvertObjectToString(value, dataType);
            return DataTypeHandler.ConvertStringToType<T>(text);
        }

        // ---- Simple types ----

        [TestCase(0)]
        [TestCase(42)]
        [TestCase(-7)]
        [TestCase(int.MaxValue)]
        [TestCase(int.MinValue)]
        public void Int_RoundTrips(int value)
        {
            Assert.AreEqual(value, RoundTrip(value, DataTypeHandler.DataType.Int));
        }

        [TestCase(0L)]
        [TestCase(long.MaxValue)]
        [TestCase(long.MinValue)]
        public void Long_RoundTrips(long value)
        {
            Assert.AreEqual(value, RoundTrip(value, DataTypeHandler.DataType.Long));
        }

        [TestCase(0f)]
        [TestCase(3.14159f)]
        [TestCase(-0.1f)]
        [TestCase(1f / 3f)]
        [TestCase(float.MaxValue)]
        [TestCase(float.MinValue)]
        [TestCase(float.Epsilon)]
        public void Float_RoundTripsExactly(float value)
        {
            Assert.AreEqual(value, RoundTrip(value, DataTypeHandler.DataType.Float));
        }

        [TestCase(0d)]
        [TestCase(0.1d)]
        [TestCase(1d / 3d)]
        [TestCase(123456789.123456789d)]
        [TestCase(double.MaxValue)]
        [TestCase(double.MinValue)]
        public void Double_RoundTripsExactly(double value)
        {
            Assert.AreEqual(value, RoundTrip(value, DataTypeHandler.DataType.Double));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Bool_RoundTrips(bool value)
        {
            Assert.AreEqual(value, RoundTrip(value, DataTypeHandler.DataType.Bool));
        }

        [TestCase("")]
        [TestCase("Player")]
        [TestCase("Commas, \"quotes\", | pipes and\nnew lines")]
        [TestCase("Ñandú, café, 日本語")]
        public void String_RoundTrips(string value)
        {
            Assert.AreEqual(value, RoundTrip(value, DataTypeHandler.DataType.String));
        }

        [Test]
        public void DateTime_RoundTrips_WithFullPrecisionAndKind()
        {
            DateTime[] values =
            {
                new DateTime(2026, 12, 5, 14, 30, 15, DateTimeKind.Utc).AddTicks(1234567),
                new DateTime(2026, 1, 31, 23, 59, 59, DateTimeKind.Local).AddTicks(42),
                new DateTime(2000, 2, 29, 0, 0, 0, DateTimeKind.Unspecified),
            };

            foreach (DateTime value in values)
            {
                DateTime loaded = RoundTrip(value, DataTypeHandler.DataType.DateTime);
                Assert.AreEqual(value.Ticks, loaded.Ticks, "Ticks changed for " + value.Kind);
                Assert.AreEqual(value.Kind, loaded.Kind);
            }
        }

        // ---- Lists ----

        [Test]
        public void ListInt_RoundTrips()
        {
            List<int> value = new List<int> { 1, -2, 0, int.MaxValue };
            CollectionAssert.AreEqual(value, RoundTrip(value, DataTypeHandler.DataType.ListInt));
        }

        [Test]
        public void ListString_RoundTrips_WithSpecialCharacters()
        {
            List<string> value = new List<string> { "a|b", "c,d", "\"quoted\"", "line\nbreak", "", "日本語" };
            CollectionAssert.AreEqual(value, RoundTrip(value, DataTypeHandler.DataType.ListString));
        }

        [Test]
        public void EmptyList_IsNotTheSameAsAListWithOneEmptyString()
        {
            List<string> empty = RoundTrip(new List<string>(), DataTypeHandler.DataType.ListString);
            List<string> oneEmpty = RoundTrip(new List<string> { "" }, DataTypeHandler.DataType.ListString);

            Assert.AreEqual(0, empty.Count);
            Assert.AreEqual(1, oneEmpty.Count);
            Assert.AreEqual("", oneEmpty[0]);
        }

        [Test]
        public void NullList_IsSavedAsAnEmptyList()
        {
            Assert.AreEqual(0, RoundTrip<List<int>>(null, DataTypeHandler.DataType.ListInt).Count);
            Assert.AreEqual(0, RoundTrip<List<string>>(null, DataTypeHandler.DataType.ListString).Count);
        }

        [TestCase("")]
        [TestCase(null)]
        public void EmptyText_LoadsAsAnEmptyList(string text)
        {
            Assert.AreEqual(0, DataTypeHandler.ConvertStringToType<List<int>>(text).Count);
            Assert.AreEqual(0, DataTypeHandler.ConvertStringToType<List<string>>(text).Count);
        }

        [Test]
        public void ListOfCustomClass_RoundTrips()
        {
            List<TestItem> value = new List<TestItem>
            {
                new TestItem { Name = "Lantern", Amount = 2, Price = 9.99f, Tags = new List<string> { "light", "camp" } },
                new TestItem { Name = "Rope, 10m", Amount = 1, Price = 0.5f, Tags = new List<string>() },
            };

            List<string> json = DataTypeHandler.ConvertGenericListToJsonStringList(value);
            string stored = DataTypeHandler.ConvertObjectToString(json, DataTypeHandler.DataType.ListString);
            List<string> loadedJson = DataTypeHandler.ConvertStringToType<List<string>>(stored);
            List<TestItem> loaded = DataTypeHandler.ConvertJsonStringListToGenericList<TestItem>(loadedJson);

            Assert.AreEqual(value.Count, loaded.Count);
            for (int i = 0; i < value.Count; i++)
            {
                Assert.AreEqual(value[i].Name, loaded[i].Name);
                Assert.AreEqual(value[i].Amount, loaded[i].Amount);
                Assert.AreEqual(value[i].Price, loaded[i].Price);
                CollectionAssert.AreEqual(value[i].Tags, loaded[i].Tags);
            }
        }

        // ---- The system language must not matter ----

        [TestCase("de-DE")]
        [TestCase("es-ES")]
        [TestCase("fr-FR")]
        public void Float_SavedOnAnotherLanguage_LoadsTheSameEverywhere(string cultureName)
        {
            // These languages write 3,14 instead of 3.14.
            Thread.CurrentThread.CurrentCulture = new CultureInfo(cultureName);
            string text = DataTypeHandler.ConvertObjectToString(3.14f, DataTypeHandler.DataType.Float);

            Assert.AreEqual("3.14", text);

            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            Assert.AreEqual(3.14f, DataTypeHandler.ConvertStringToType<float>(text));
        }

        [TestCase("de-DE")]
        [TestCase("es-ES")]
        public void Double_SavedOnAnotherLanguage_LoadsTheSameEverywhere(string cultureName)
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo(cultureName);
            string text = DataTypeHandler.ConvertObjectToString(1234.5d, DataTypeHandler.DataType.Double);

            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            Assert.AreEqual(1234.5d, DataTypeHandler.ConvertStringToType<double>(text));
        }

        [TestCase("de-DE")]
        [TestCase("ja-JP")]
        [TestCase("ar-SA")]
        public void DateTime_SavedOnAnotherLanguage_LoadsTheSameEverywhere(string cultureName)
        {
            DateTime value = new DateTime(2026, 12, 5, 14, 30, 0, DateTimeKind.Utc);

            Thread.CurrentThread.CurrentCulture = new CultureInfo(cultureName);
            string text = DataTypeHandler.ConvertObjectToString(value, DataTypeHandler.DataType.DateTime);

            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            Assert.AreEqual(value, DataTypeHandler.ConvertStringToType<DateTime>(text));
        }

        // ---- Bad input and helpers ----

        [Test]
        public void InvalidText_ThrowsFormatException()
        {
            Assert.Throws<FormatException>(() => DataTypeHandler.ConvertStringToType<int>("not a number"));
            Assert.Throws<FormatException>(() => DataTypeHandler.ConvertStringToType<float>("3,14"));
            Assert.Throws<FormatException>(() => DataTypeHandler.ConvertStringToType<DateTime>("05/12/2026"));
        }

        [Test]
        public void GetTypeFromEnum_ReturnsTheRightType()
        {
            Assert.AreEqual(typeof(int), DataTypeHandler.GetTypeFromEnum(DataTypeHandler.DataType.Int));
            Assert.AreEqual(typeof(long), DataTypeHandler.GetTypeFromEnum(DataTypeHandler.DataType.Long));
            Assert.AreEqual(typeof(float), DataTypeHandler.GetTypeFromEnum(DataTypeHandler.DataType.Float));
            Assert.AreEqual(typeof(double), DataTypeHandler.GetTypeFromEnum(DataTypeHandler.DataType.Double));
            Assert.AreEqual(typeof(bool), DataTypeHandler.GetTypeFromEnum(DataTypeHandler.DataType.Bool));
            Assert.AreEqual(typeof(string), DataTypeHandler.GetTypeFromEnum(DataTypeHandler.DataType.String));
            Assert.AreEqual(typeof(DateTime), DataTypeHandler.GetTypeFromEnum(DataTypeHandler.DataType.DateTime));
            Assert.AreEqual(typeof(List<int>), DataTypeHandler.GetTypeFromEnum(DataTypeHandler.DataType.ListInt));
            Assert.AreEqual(typeof(List<string>), DataTypeHandler.GetTypeFromEnum(DataTypeHandler.DataType.ListString));
        }

        [Test]
        public void IsListType_IsTrueOnlyForTheListTypes()
        {
            Assert.IsTrue(DataTypeHandler.IsListType(typeof(List<int>)));
            Assert.IsTrue(DataTypeHandler.IsListType(typeof(List<string>)));
            Assert.IsFalse(DataTypeHandler.IsListType(typeof(int)));
            Assert.IsFalse(DataTypeHandler.IsListType(typeof(string)));
        }
    }
}
