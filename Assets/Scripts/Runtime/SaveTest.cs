using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Noys.Save;
using TMPro;
using Unity.VisualScripting;

namespace Noys.Save
{
    [System.Serializable]
    public class TestClass
    {
        public int Int;
        public float Float;
        public string String;
    }

    [System.Serializable]
    public struct TestStruct
    {
        public int Int; 
        public float Float; 
        public string String;
    }

    public class SaveTest : MonoBehaviour
    {
        [SerializeField]
        private int _playerLife = 0;
        [SerializeField]
        private float _floatValueToSet;
        [SerializeField]
        private double _doubleValueToSet;
        [SerializeField]
        private bool _boolValueToSet;
        [SerializeField]
        private string _stringValueToSet;
        [SerializeField]
        private List<int> _listIntValueToSet;
        [SerializeField]
        private List<string> _listStringValueToSet;
        [SerializeField]
        private List<TestClass> _listTestClassToSet;
        [SerializeField]
        private List<TestStruct> _listTestStructToSet;

        [ContextMenu("Test Set Int")]
        private void TestSetInt()
        {
            NoysSave.Instance.SetValue("PlayerLife", _playerLife);
        }

        [ContextMenu("Test Set Float")]
        private void TestSetFloat()
        {
            NoysSave.Instance.SetValue("Float", _floatValueToSet);
        }

        [ContextMenu("Test Set Double")]
        private void TestSetDouble()
        {
            NoysSave.Instance.SetValue("Double", _doubleValueToSet);
        }

        [ContextMenu("Test Set Bool")]
        private void TestSetBool()
        {
            NoysSave.Instance.SetValue("Bool", _boolValueToSet);
        }

        [ContextMenu("Test Set String")]
        private void TestSetString()
        {
            NoysSave.Instance.SetValue("String", _stringValueToSet);
        }

        [ContextMenu("Test Set List Int")]
        private void TestSetListInt()
        {
            NoysSave.Instance.SetValue("ListInt", _listIntValueToSet);
        }

        [ContextMenu("Test Set List String")]
        private void TestSetListString()
        {
            NoysSave.Instance.SetValue("ListString", _listStringValueToSet);
        }

        [ContextMenu("Test Set List Class")]
        private void TestSetListClass()
        {
            NoysSave.Instance.SetValueFromGenericList("ListClass", _listTestClassToSet);
        }

        [ContextMenu("Test Set List Struct")]
        private void TestSetListStruct()
        {
            NoysSave.Instance.SetValueFromGenericList("ListStruct", _listTestStructToSet);
        }

        [ContextMenu("Test Get")]
        private void TestGet()
        {
            //int playerLife = NoysSave.Instance.GetValue<int>("PlayerLife");
            //Debug.Log(playerLife);

            //float float_ = NoysSave.Instance.GetValue<float>("Float");
            //Debug.Log(float_);

            //double double_ = NoysSave.Instance.GetValue<double>("Double");
            //Debug.Log(double_);

            //bool bool_ = NoysSave.Instance.GetValue<bool>("Bool");
            //Debug.Log(bool_);

            //string string_ = NoysSave.Instance.GetValue<string>("String");
            //Debug.Log(string_);

            List<int> listInt_ = NoysSave.Instance.GetValue<List<int>>("ListInt");
            foreach (int item in listInt_)
            {
                Debug.Log(item);
            }

            List<string> listString_ = NoysSave.Instance.GetValue<List<string>>("ListString");
            foreach (string item in listString_)
            {
                Debug.Log(item);
            }

            List<TestClass> listClass_ = NoysSave.Instance.GetValueAsGenericList<TestClass>("ListClass");

            if (listClass_ != null )
            {
                foreach (var item in listClass_)
                {
                    Debug.Log(item.Int);
                    Debug.Log(item.Float);
                    Debug.Log(item.String);
                }
            }

            List<TestStruct> listStruct_ = NoysSave.Instance.GetValueAsGenericList<TestStruct>("ListStruct");

            if (listStruct_ != null )
            {
                foreach (var item in listStruct_)
                {
                    Debug.Log(item.Int);
                    Debug.Log(item.Float);
                    Debug.Log(item.String);
                }
            }
        }

        [ContextMenu("Test Save")]
        private void TestSave()
        {
            NoysSave.Instance.Save();
        }

        [ContextMenu("Test Load")]
        private void TestLoad()
        {
            NoysSave.Instance.Load();
        }
    }
}
