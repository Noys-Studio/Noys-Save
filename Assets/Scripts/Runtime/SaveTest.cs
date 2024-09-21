using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Noys.Save;
using TMPro;
using Sirenix.OdinInspector;

public class TestClass
{
    public string Name;
    public string Description;
}

public struct TestStruct
{
    public string Name;
    public string Description;
}

public enum TestEnum
{
    TestOne,
    TestTwo,
    TestThree, 
    TestFour
}

public class SaveTest : MonoBehaviour, IDataPersistence
{
    public void SaveData(GameData data)
    {
        data.SetValue("int", 5);
        data.SetValue("float", (float)5.45);
        data.SetValue("double", 5.45);
        data.SetValue("bool", true);
        data.SetValue("char", (char)5);
        data.SetValue("long", (long)5);
        data.SetValue("byte", (byte)5);
        data.SetValue("short", (short)5);
        data.SetValue("string", "I am a string");
        data.SetValue("array", new int[] { 1, 2, 3, 4 });
        data.SetValue("list", new List<int> { 1, 2, 3, 4 });
        data.SetValue("struct", new TestStruct { Name = "Name", Description = "Description" });
        data.SetValue("arrayOfStructs", new TestStruct[]
        {
            new() { Name = "Name1", Description = "Description1"},
            new() { Name = "Name2", Description = "Description2"}
        });
        data.SetValue("listOfStructs", new List<TestStruct> 
        { 
            new() { Name = "Name1", Description = "Description1"},
            new() { Name = "Name2", Description = "Description2"} 
        });
        data.SetValue("class", new TestClass { Name = "Name", Description = "Description" });
        data.SetValue("arrayOfClasses", new TestClass[]
        {
            new() { Name = "Name1", Description = "Description1"},
            new() { Name = "Name2", Description = "Description2"}
        });
        data.SetValue("listOfClasses", new List<TestClass>
        {
            new() { Name = "Name1", Description = "Description1"},
            new() { Name = "Name2", Description = "Description2"}
        });
        data.SetValue("SerializableDictionary", new SerializableDictionary<string, int>
        {
            { "One", 1 },
            { "Two", 2 },
            { "Three", 3 },
            { "Four", 4 }
        });
        data.SetValue("enum", TestEnum.TestTwo);
        data.SetValue("Vector3", new Vector3(34f, 23f, 56f));
        data.SetValue("Quaternion", new Quaternion(2f, 3f, 4f, 5f));
        data.SetValue("Color", new Color(45f, 34f, 23f));
    }

    public void LoadData(GameData data)
    {
        // int
        int int_ = data.GetValue<int>("int");
        Debug.Log(int_);
        Debug.Assert(int_ == 5);

        // float
        float float_ = data.GetValue<float>("float");
        Debug.Log(float_);
        Debug.Assert(float_ == 5.45f);

        // double
        double double_ = data.GetValue<double>("double");
        Debug.Log(double_);
        Debug.Assert(double_ == 5.45);

        // bool
        bool bool_ = data.GetValue<bool>("bool");
        Debug.Log(bool_);
        Debug.Assert(bool_ == true);

        // char
        char char_ = data.GetValue<char>("char");
        Debug.Log(char_);
        Debug.Assert(char_ == (char)5);

        // long
        long long_ = data.GetValue<long>("long");
        Debug.Log(long_);
        Debug.Assert(long_ == 5L);

        // byte
        byte byte_ = data.GetValue<byte>("byte");
        Debug.Log(byte_);
        Debug.Assert(byte_ == 5);

        // short
        short short_ = data.GetValue<short>("short");
        Debug.Log(short_);
        Debug.Assert(short_ == (short)5);

        // string
        string string_ = data.GetValue<string>("string");
        Debug.Log(string_);
        Debug.Assert(string_ == "I am a string");

        // array (int[])
        int[] array_ = data.GetValue<int[]>("array");
        if (array_ != null)
        {
            Debug.Log(string.Join(", ", array_));
            Debug.Assert(array_.Length == 4);
            Debug.Assert(array_[0] == 1 && array_[1] == 2 && array_[2] == 3 && array_[3] == 4);
        }

        // list (List<int>)
        List<int> list_ = data.GetValue<List<int>>("list");
        if (list_ != null)
        {
            Debug.Log(string.Join(", ", list_));
            Debug.Assert(list_.Count == 4);
            Debug.Assert(list_[0] == 1 && list_[1] == 2 && list_[2] == 3 && list_[3] == 4);
        }

        // struct (TestStruct)
        TestStruct struct_ = data.GetValue<TestStruct>("struct");
        Debug.Log($"{struct_.Name}, {struct_.Description}");
        Debug.Assert(struct_.Name == "Name");
        Debug.Assert(struct_.Description == "Description");

        // array of structs (TestStruct[])
        TestStruct[] arrayOfStructs_ = data.GetValue<TestStruct[]>("arrayOfStructs");
        if (arrayOfStructs_ != null)
        {
            Debug.Log($"{arrayOfStructs_[0].Name}, {arrayOfStructs_[0].Description}");
            Debug.Log($"{arrayOfStructs_[1].Name}, {arrayOfStructs_[1].Description}");
            Debug.Assert(arrayOfStructs_.Length == 2);
            Debug.Assert(arrayOfStructs_[0].Name == "Name1" && arrayOfStructs_[0].Description == "Description1");
            Debug.Assert(arrayOfStructs_[1].Name == "Name2" && arrayOfStructs_[1].Description == "Description2");
        }

        // list of structs (List<TestStruct>)
        List<TestStruct> listOfStructs_ = data.GetValue<List<TestStruct>>("listOfStructs");
        if (listOfStructs_ != null)
        {
            Debug.Log($"{listOfStructs_[0].Name}, {listOfStructs_[0].Description}");
            Debug.Log($"{listOfStructs_[1].Name}, {listOfStructs_[1].Description}");
            Debug.Assert(listOfStructs_.Count == 2);
            Debug.Assert(listOfStructs_[0].Name == "Name1" && listOfStructs_[0].Description == "Description1");
            Debug.Assert(listOfStructs_[1].Name == "Name2" && listOfStructs_[1].Description == "Description2");
        }

        // class (TestClass)
        TestClass class_ = data.GetValue<TestClass>("class");
        if (class_ != null)
        {
            Debug.Log($"{class_.Name}, {class_.Description}");
            Debug.Assert(class_.Name == "Name");
            Debug.Assert(class_.Description == "Description");
        }

        // array of classes (TestClass[])
        TestClass[] arrayOfClasses_ = data.GetValue<TestClass[]>("arrayOfClasses");
        if (arrayOfClasses_ != null)
        {
            Debug.Log($"{arrayOfClasses_[0].Name}, {arrayOfClasses_[0].Description}");
            Debug.Log($"{arrayOfClasses_[1].Name}, {arrayOfClasses_[1].Description}");
            Debug.Assert(arrayOfClasses_.Length == 2);
            Debug.Assert(arrayOfClasses_[0].Name == "Name1" && arrayOfClasses_[0].Description == "Description1");
            Debug.Assert(arrayOfClasses_[1].Name == "Name2" && arrayOfClasses_[1].Description == "Description2");
        }

        // list of classes (List<TestClass>)
        List<TestClass> listOfClasses_ = data.GetValue<List<TestClass>>("listOfClasses");
        if (listOfClasses_ != null)
        {
            Debug.Log($"{listOfClasses_[0].Name}, {listOfClasses_[0].Description}");
            Debug.Log($"{listOfClasses_[1].Name}, {listOfClasses_[1].Description}");
            Debug.Assert(listOfClasses_.Count == 2);
            Debug.Assert(listOfClasses_[0].Name == "Name1" && listOfClasses_[0].Description == "Description1");
            Debug.Assert(listOfClasses_[1].Name == "Name2" && listOfClasses_[1].Description == "Description2");
        }

        // SerializableDictionary (SerializableDictionary<string, int>)
        SerializableDictionary<string, int> serializableDictionary_ = 
            data.GetValue<SerializableDictionary<string, int>>("SerializableDictionary");
        if (serializableDictionary_ != null)
        {
            Debug.Log(string.Join(", ", serializableDictionary_));
            Debug.Assert(serializableDictionary_.Count == 4);
            Debug.Assert(serializableDictionary_["One"] == 1);
            Debug.Assert(serializableDictionary_["Two"] == 2);
            Debug.Assert(serializableDictionary_["Three"] == 3);
            Debug.Assert(serializableDictionary_["Four"] == 4);
        }

        // enum (TestEnum)
        TestEnum enum_ = data.GetValue<TestEnum>("enum");
        Debug.Log(enum_);
        Debug.Assert(enum_ == TestEnum.TestTwo);

        // Vector3
        Vector3 vector3_ = data.GetValue<Vector3>("Vector3");
        Debug.Log(vector3_);
        Debug.Assert(vector3_ == new Vector3(34f, 23f, 56f));

        // Quaternion
        Quaternion quaternion_ = data.GetValue<Quaternion>("Quaternion");
        Debug.Log(quaternion_);
        Debug.Assert(quaternion_ == new Quaternion(2f, 3f, 4f, 5f));

        // Color
        Color color_ = data.GetValue<Color>("Color");
        Debug.Log(color_);
        Debug.Assert(color_ == new Color(45f, 34f, 23f));
    }
}
