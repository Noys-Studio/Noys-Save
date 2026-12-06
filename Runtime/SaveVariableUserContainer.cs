using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Noys.Save
{
    /// <summary>
    /// The root object of a save file. JsonUtility can't serialize a bare list, so the list is wrapped in this class.
    /// </summary>
    [Serializable]
    public class SaveVariableUserContainer
    {
        public List<SaveVariableUser> SaveVariablesUser;
    }
}
