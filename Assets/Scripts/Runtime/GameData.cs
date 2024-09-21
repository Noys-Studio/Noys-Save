using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Noys.Save
{
    [System.Serializable]
    public class GameData
    {
        private Dictionary<string, DataWrapper> _data = new Dictionary<string, DataWrapper>();

        public void SetValue(string key, object value)
        {
            _data[key] = new DataWrapper(value);
        }

        public T GetValue<T>(string key)
        {
            if (_data.TryGetValue(key, out DataWrapper dataWrapper))
            {
                return dataWrapper.GetValue<T>();
            }
            else
            {
                Debug.LogWarning($"Key '{key}' not found in the game data.");
                return default(T);
            }
        }
    }
}
