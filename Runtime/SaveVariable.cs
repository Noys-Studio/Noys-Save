using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Noys.Save
{
    [Serializable]
    public class SaveVariable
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

        public Guid Guid
        {
            get
            {
                return Guid.Parse(GuidAsString);
            }
        }
    }
}
