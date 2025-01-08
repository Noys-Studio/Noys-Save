using Noys.Save;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Noys.Save
{
    [Serializable]
    public class SaveVariableBackup : ScriptableObject
    {
        [ReadOnly]
        public string GuidAsString;
        [ReadOnly]
        public string Collection;
        [ReadOnly]
        public string Name;
        [ReadOnly]
        public string Description;
        [ReadOnly]
        public DataTypeHandler.DataType DataType;
        [ReadOnly]
        public string DefaultValue;

        public Guid Guid => Guid.Parse(GuidAsString);
    }
}
