using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Noys.Save;
using TMPro;
using Sirenix.OdinInspector;
using Unity.VisualScripting;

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

public class SaveTest : MonoBehaviour
{
    [Button("Test Load")]
    private void TestLoad()
    {
        NoysSave.Instance.Load();
        //bool bool_ = NoysSave.Instance.Get<bool>("Bool");
        //Debug.Log(bool_);
        //double double_ = NoysSave.Instance.Get<double>("Double");
        //Debug.Log(double_);
        //float float_ = NoysSave.Instance.Get<float>("Float");
        //Debug.Log(float_);
        //int int_ = NoysSave.Instance.Get<int>("Int");
        //Debug.Log(int_);
        //string string_ = NoysSave.Instance.Get<string>("String");
        //Debug.Log(string_);
        //List<int> listInt_ = NoysSave.Instance.Get<List<int>>("ListInt");
        //Debug.Log(listInt_[0]);
    }

    [Button("Test Save")]
    private void TestSave()
    {
        NoysSave.Instance.Set("Bool", true);
        NoysSave.Instance.Set("Double", 100.10);
        NoysSave.Instance.Set("Float", 100.10f);
        NoysSave.Instance.Set("Int", 100);
        NoysSave.Instance.Set("String", "Non-Default");
        List<int> listInt_ = NoysSave.Instance.Get<List<int>>("ListInt");
        listInt_[0] = 10;
        NoysSave.Instance.Set("ListInt", listInt_);

        NoysSave.Instance.Save();
    }
}
