using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Noys.Save;
using TMPro;
using Sirenix.OdinInspector;
using Unity.VisualScripting;

namespace Noys.Save
{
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

        [Button("Test Set Int")]
        private void TestSetInt()
        {
            NoysSave.Instance.SetValue("PlayerLife", _playerLife);
        }

        // Float
        [Button("Test Set Float")]
        private void TestSetFloat()
        {
            NoysSave.Instance.SetValue("Float", _floatValueToSet);
        }

        // Double
        [Button("Test Set Double")]
        private void TestSetDouble()
        {
            NoysSave.Instance.SetValue("Double", _doubleValueToSet);
        }

        // Bool
        [Button("Test Set Bool")]
        private void TestSetBool()
        {
            NoysSave.Instance.SetValue("Bool", _boolValueToSet);
        }

        // String
        [Button("Test Set String")]
        private void TestSetString()
        {
            NoysSave.Instance.SetValue("String", _stringValueToSet);
        }

        [Button("Test Get")]
        private void TestGet()
        {
            int playerLife = NoysSave.Instance.GetValue<int>("PlayerLife");



            Debug.Log(playerLife);
            float float_ = NoysSave.Instance.GetValue<float>("Float");
            Debug.Log(float_);
            double double_ = NoysSave.Instance.GetValue<double>("Double");
            Debug.Log(double_);
            bool bool_ = NoysSave.Instance.GetValue<bool>("Bool");
            Debug.Log(bool_);
            string string_ = NoysSave.Instance.GetValue<string>("String");
            Debug.Log(string_);
        }

        [Button("Test Save")]
        private void TestSave()
        {
            NoysSave.Instance.Save();
        }

        [Button("Test Load")]
        private void TestLoad()
        {
            NoysSave.Instance.Load();
        }
    }
}
