using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveVariable : ScriptableObject
{
    public string Id;
    [ValueDropdown("GetAllCollectionEnumTypes")]
    public CollectionEnumType Collection;
    public string Name;
    public Type Type;
    public object Value;
    public object DefaultValue;

    private IEnumerable<ValueDropdownItem<CollectionEnumType>> GetAllCollectionEnumTypes()
    {
        // Find all ScriptableObjects of type MyScriptableObject in the project
        var allScriptableObjects = Resources.FindObjectsOfTypeAll<CollectionEnumType>();

        // Create a list to store the dropdown items
        var dropdownItems = new List<ValueDropdownItem<CollectionEnumType>>();

        foreach (var scriptableObject in allScriptableObjects)
        {
            // Add each ScriptableObject to the dropdown list with its name
            dropdownItems.Add(new ValueDropdownItem<CollectionEnumType>(scriptableObject.Name, scriptableObject));
        }

        return dropdownItems;
    }
}
