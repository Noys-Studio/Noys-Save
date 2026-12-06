using UnityEditor;
using UnityEngine;

namespace Noys.Save.Samples
{
    /// <summary>
    /// Creates the save variables the Basic Usage sample needs.
    /// Menu: Noys > NoysSave > Samples > Create Sample Variables.
    /// Variables that already exist are skipped, so it's safe to run more than once.
    /// </summary>
    public static class SaveSampleSetup
    {
        private const string Collection = "Samples";

        [MenuItem("Noys/NoysSave/Samples/Create Sample Variables")]
        public static void CreateSampleVariables()
        {
            int created = 0;

            created += Create(SaveSample.CoinsVariable, "Coins collected in the sample",
                DataTypeHandler.DataType.Int, DataTypeHandler.ConvertObjectToString(100, DataTypeHandler.DataType.Int));
            created += Create(SaveSample.PlayerNameVariable, "The player's name in the sample",
                DataTypeHandler.DataType.String, "Player");
            created += Create(SaveSample.MusicVolumeVariable, "Music volume in the sample, from 0 to 1",
                DataTypeHandler.DataType.Float, DataTypeHandler.ConvertObjectToString(0.8f, DataTypeHandler.DataType.Float));
            // An empty default means "never saved": GetValue returns default(DateTime).
            created += Create(SaveSample.LastSavedVariable, "When the sample was last saved",
                DataTypeHandler.DataType.DateTime, "");
            created += Create(SaveSample.UnlockedLevelsVariable, "Levels unlocked in the sample",
                DataTypeHandler.DataType.ListInt, "");
            // Lists of your own classes are stored in a ListString variable.
            created += Create(SaveSample.InventoryVariable, "The sample's inventory (a list of SampleItem)",
                DataTypeHandler.DataType.ListString, "");

            Debug.Log(created > 0
                ? $"Noys Save sample: created {created} save variable(s) in the '{Collection}' collection."
                : "Noys Save sample: all sample variables already exist.");
        }

        private static int Create(string name, string description, DataTypeHandler.DataType dataType, string defaultValue)
        {
            if (NoysSave.Instance.GetSaveVariable(name) != null)
            {
                return 0;
            }

            SaveVariableWindow.CreateSaveVariable(Collection, name, description, dataType, defaultValue);
            return 1;
        }
    }
}
