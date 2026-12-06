using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Based on SerializableDictionary.cs from "save-load-system" by Trever Mock (Shaped by Rain Studios),
// https://github.com/shapedbyrainstudios/save-load-system
// Copyright (c) 2023 Shaped by Rain Studios. Used under the MIT License (see THIRD-PARTY-NOTICES.md).

namespace Noys.Save
{
    /// <summary>
    /// A Dictionary that Unity (and JsonUtility) can serialize. Unity can't serialize dictionaries,
    /// so the keys and values are copied into two lists before saving and rebuilt after loading.
    /// </summary>
    [System.Serializable]
    public class SerializableDictionary<TKey, TValue> : Dictionary<TKey, TValue>, ISerializationCallbackReceiver
    {
        [SerializeField]
        private List<TKey> keys = new List<TKey>();

        [SerializeField]
        private List<TValue> values = new List<TValue>(); 

        public void OnBeforeSerialize()
        {
            keys.Clear();
            values.Clear();
            foreach (KeyValuePair<TKey, TValue> kvp in this)
            {
                keys.Add(kvp.Key);
                values.Add(kvp.Value);
            }
        }

        public void OnAfterDeserialize()
        {
            this.Clear();

            if (keys.Count != values.Count)
            {
                Debug.LogError("Tried to deserialize a SerializableDictionary, but the amount of keys("
                    + keys.Count + ") does not match the number of values (" + values.Count +
                    ") which indicates that something went wrong");
            }

            for (int i = 0; i < keys.Count; i++)
            {
                this.Add(keys[i], values[i]);
            }
        }
    }
}
