using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

namespace Noys.Save
{
    [CreateAssetMenu(fileName = "NoysSaveSettings", menuName = "NoysSave/NoysSaveSettings")]
    public class NoysSaveSettings : ScriptableObject
    {
        [Tooltip("Compress save files in release builds, so they are smaller and not readable in a text editor. " +
            "The editor and development builds always write plain JSON, for easy debugging. " +
            "This is obfuscation, not security.")]
        public bool CompressInReleaseBuilds = true;
        public List<string> SaveFiles = new List<string> { "default" };
        [ValueDropdown("GetSaveFiles")]
        public string _selectedSaveFile;

        public string SelectedSaveFile
        {
            get => _selectedSaveFile;
            set
            {
                if (_selectedSaveFile != value)
                {
                    _selectedSaveFile = value;
                }
            }
        }

        private IEnumerable<string> GetSaveFiles()
        {
            return SaveFiles;
        }
    }
}
