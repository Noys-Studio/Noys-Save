using Noys.Save;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Noys.Save
{
    /// <summary>
    /// A copy of one SaveVariable definition, stored as its own asset in Assets/SaveVariableBackups.
    /// One file per variable means definitions survive if the SaveVariableController asset is lost,
    /// and version control shows each variable change as a separate file.
    /// </summary>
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
