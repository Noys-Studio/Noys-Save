using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Noys.Save
{
    /// <summary>
    /// A collection (category) for save variables. The asset's name is the collection's name.
    /// Every CollectionEnumType in a Resources folder shows up in the Save Variable window's dropdown.
    /// </summary>
    [CreateAssetMenu(fileName = "CollectionEnumType", menuName = "NoysSave/CollectionEnumType")]
    public class CollectionEnumType : ScriptableObject
    {
    }
}
