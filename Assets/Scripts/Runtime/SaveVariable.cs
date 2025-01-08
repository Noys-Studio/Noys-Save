using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Noys.Save
{
    [Serializable]
    public class SaveVariable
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

        public Guid Guid
        {
            get
            {
                return Guid.Parse(GuidAsString);
            }
        }
    }
}
