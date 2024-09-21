using Noys.Save;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Noys.Save
{
    public interface IDataPersistence
    {
        void LoadData(GameData data);

        void SaveData(GameData data);
    }
}
