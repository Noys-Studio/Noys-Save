using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Noys.Save
{
    [Serializable]
    public class DataWrapper
    {
        public Type DataType { get; private set; }
        public object Value { get; private set; }

        public DataWrapper(object value)
        {
            Value = value;
            DataType = value?.GetType();
        }

        public T GetValue<T>()
        {
            if (Value is T)
            {
                return (T)Value;
            }
            else
            {
                throw new InvalidCastException($"Cannot cast object of type {DataType} to {typeof(T)}.");
            }
        }
    }
}
