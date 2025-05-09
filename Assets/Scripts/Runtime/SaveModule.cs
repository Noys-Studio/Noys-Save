using Pathfinding.RVO;
using UnityEngine;

namespace Noys.Save
{
    public class SaveModuleDefaultValues: ScriptableObject { }

    public abstract class SaveModule
    {
        private SaveModuleDefaultValues _defaultValues;

        public SaveModule(SaveModuleDefaultValues defaultValues = null)
        {
            _defaultValues = defaultValues;
        }

        public virtual void LoadModule() { }
        public virtual void LoadData() { }
        public virtual void SaveData() { }
        public virtual void ResetData() { }
        public virtual void UnloadModule() { }
    }
}
