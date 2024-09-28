using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Noys.Save
{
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
