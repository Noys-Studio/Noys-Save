using NUnit.Framework;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NoysSaveSettings", menuName = "NoysSave/NoysSaveSettings")]
public class NoysSaveSettings : ScriptableObject
{
    public bool UseEncryption = true;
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
