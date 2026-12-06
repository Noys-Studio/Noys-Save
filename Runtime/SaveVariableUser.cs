using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Noys.Save
{
    /// <summary>
    /// The player's value for one save variable, stored as text. Matched to its SaveVariable
    /// definition by GUID. A list of these is what gets written to the save file.
    /// </summary>
    [Serializable]
    public class SaveVariableUser
    {
        public string GuidAsString;
        public string Value;

        public Guid Guid
        {
            get
            {
                return Guid.Parse(GuidAsString);
            }
        }
    }
}
