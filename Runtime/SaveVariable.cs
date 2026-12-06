using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Noys.Save
{
    /// <summary>
    /// The definition of one save variable, made in the Save Variable window.
    /// It's the same for every player; the player's own value is stored in a SaveVariableUser
    /// with the same GUID. Fields are read-only in the Inspector: change them through the editor tools.
    /// </summary>
    [Serializable]
    public class SaveVariable
    {
        /// <summary>Unique ID. Links the definition to the player's value, even if the name changes.</summary>
        [ReadOnlyInInspector]
        public string GuidAsString;
        /// <summary>A category to keep variables organized (e.g. Inventory, Player). Has no effect on saving.</summary>
        [ReadOnlyInInspector]
        public string Collection;
        /// <summary>The name used in code, e.g. GetValue&lt;int&gt;("MoneyAmount").</summary>
        [ReadOnlyInInspector]
        public string Name;
        [ReadOnlyInInspector]
        public string Description;
        [ReadOnlyInInspector]
        public DataTypeHandler.DataType DataType;
        /// <summary>The value a new player starts with, stored as text (see DataTypeHandler).</summary>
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
