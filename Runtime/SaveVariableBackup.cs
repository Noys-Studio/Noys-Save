using Noys.Save;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Noys.Save
{
    [Serializable]
    public class SaveVariableBackup : ScriptableObject
    {
        [ReadOnlyInInspector]
        public string GuidAsString;
        [ReadOnlyInInspector]
        public string Collection;
        [ReadOnlyInInspector]
        public string Name;
        [ReadOnlyInInspector]
        public string Description;
        [ReadOnlyInInspector]
        public DataTypeHandler.DataType DataType;
        [ReadOnlyInInspector]
        public string DefaultValue;

        public Guid Guid => Guid.Parse(GuidAsString);
    }
}
