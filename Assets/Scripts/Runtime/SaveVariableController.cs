using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Noys.Save
{
    [Serializable]
    public class SaveVariableController : ScriptableObject
    {
        [SerializeField]
        private List<SaveVariable> _saveVariables;

        [Button("Reset Save Variables")]
        private void ResetSaveVariables()
        {
            _saveVariables.Clear();
        }

        [NonSerialized]
        private Dictionary<Guid, int> _guidToSaveVariableIdx;
        [NonSerialized]
        private Dictionary<string, Guid> _nameToSaveVariableGuid;

        [NonSerialized]
        private List<SaveVariableUser> _saveVariablesUser;
        [NonSerialized]
        private Dictionary<Guid, int> _guidToSaveVariableUserIdx;

        public List<SaveVariableUser> SaveVariablesUser
        {
            get { return _saveVariablesUser; }
            set { _saveVariablesUser = value; }
        }

        public void Initialize(FileDataHandler fileDataHandler)
        {
            if (_saveVariables == null)
            {
                _saveVariables = new List<SaveVariable>();
            }
            _guidToSaveVariableIdx = new Dictionary<Guid, int>();
            _nameToSaveVariableGuid = new Dictionary<string, Guid>();

            for (int i = 0; i < _saveVariables.Count; i++)
            {
                SaveVariable sv = _saveVariables[i];
                _guidToSaveVariableIdx.Add(sv.Guid, i);
                _nameToSaveVariableGuid.Add(sv.Name, sv.Guid);
            }

            _guidToSaveVariableUserIdx = new Dictionary<Guid, int>();
            _saveVariablesUser = new List<SaveVariableUser>();
            for (int i = 0; i < _saveVariables.Count; i++)
            {
                SaveVariable sv = _saveVariables[i];
                SaveVariableUser svu = new SaveVariableUser()
                {
                    GuidAsString = sv.GuidAsString,
                    Value = sv.DefaultValue,
                };
                _saveVariablesUser.Add(svu);
                _guidToSaveVariableUserIdx.Add(svu.Guid, i);
            }
        }

        public void AddSaveVariable(SaveVariable saveVariable)
        {
            _saveVariables.Add(saveVariable);
            _guidToSaveVariableIdx.Add(saveVariable.Guid, _saveVariables.Count - 1);
            _nameToSaveVariableGuid.Add(saveVariable.Name, saveVariable.Guid);

            SaveVariableUser saveVariableUser = new()
            {
                GuidAsString = saveVariable.GuidAsString,
                Value = saveVariable.DefaultValue
            };
            _saveVariablesUser.Add(saveVariableUser);
            _guidToSaveVariableUserIdx.Add(saveVariableUser.Guid, _saveVariablesUser.Count - 1);

            NoysSave.Instance.Save();
        }

        public SaveVariable GetSaveVariable(string name)
        {
            Guid guid = _nameToSaveVariableGuid[name];
            int idx = _guidToSaveVariableIdx[guid];
            return _saveVariables[idx];
        }

        public SaveVariableUser GetSaveVariableUser(string name)
        {
            Guid guid = _nameToSaveVariableGuid[name];
            int idx = _guidToSaveVariableUserIdx[guid];
            return _saveVariablesUser[idx];
        }
    }
}
