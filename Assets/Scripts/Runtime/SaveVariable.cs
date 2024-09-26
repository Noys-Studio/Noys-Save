using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Noys.Save
{
    public class SaveVariable<T> : SaveVariableBase
    {
        public T Value;
        public T DefaultValue;

        public override object GetDefaultValue()
        {
            return DefaultValue;
        }

        public override object GetValue()
        {
            return Value;
        }

        public override void SetDefaultValue(object value)
        {
            DefaultValue = (T)value;
        }

        public override void SetValue(object value)
        {
            Value = (T)value;
        }
    }
}
