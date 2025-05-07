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

        public abstract void FindObjects();
        public abstract void Save();
        public abstract void Initialize();
        public abstract void ResetValues();
    }
}
