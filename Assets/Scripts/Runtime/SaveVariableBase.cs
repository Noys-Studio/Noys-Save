using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

[Serializable]
public abstract class SaveVariableBase : ScriptableObject
{
    public string Guid;
    public string Collection;
    public string Name;
    public string TypeAsString;

    public abstract object GetValue();
    public abstract void SetValue(object value);
    public abstract object GetDefaultValue();
    public abstract void SetDefaultValue(object value);

    public void GenerateGuid()
    {
        Guid = System.Guid.NewGuid().ToString();
    }

    public Type CastType()
    {
        return Type.GetType(TypeAsString);
    }
}
