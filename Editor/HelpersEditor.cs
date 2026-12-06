using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEngine;

namespace Noys.Save
{
    /// <summary>
    /// Shared editor GUI helpers for the Noys Save windows.
    /// </summary>
    public static class HelpersEditor
    {
        /// <summary>
        /// Draws the right input field for a DataType (int field, toggle, list editor...) and returns the edited value.
        /// </summary>
        public static object GetInputFieldForDataType(DataTypeHandler.DataType dataType, object currentValue)
        {
            switch (dataType)
            {
                case DataTypeHandler.DataType.Int:
                    return EditorGUILayout.IntField(currentValue != null ? (int)currentValue : 0);
                case DataTypeHandler.DataType.Float:
                    return EditorGUILayout.FloatField(currentValue != null ? (float)currentValue : 0f);
                case DataTypeHandler.DataType.Double:
                    return EditorGUILayout.DoubleField(currentValue != null ? (double)currentValue : 0.0);
                case DataTypeHandler.DataType.Long:
                    return EditorGUILayout.LongField(currentValue != null ? (long)currentValue : 0);
                case DataTypeHandler.DataType.Bool:
                    return EditorGUILayout.Toggle(currentValue != null ? (bool)currentValue : false);
                case DataTypeHandler.DataType.String:
                    return EditorGUILayout.TextField(currentValue != null ? (string)currentValue : "");
                case DataTypeHandler.DataType.DateTime:
                    string dateTimeStr = currentValue != null
                        ? ((DateTime)currentValue).ToString("o", CultureInfo.InvariantCulture)
                        : DateTime.Now.ToString("o", CultureInfo.InvariantCulture);
                    string newDateTimeStr = EditorGUILayout.TextField(dateTimeStr);
                    return DateTime.TryParseExact(newDateTimeStr, "o", CultureInfo.InvariantCulture,
                        DateTimeStyles.RoundtripKind, out DateTime result) ? result : DateTime.Now;
                case DataTypeHandler.DataType.ListInt:
                    return DisplayList(
                        currentValue as List<int>,
                        (label, value) => EditorGUILayout.IntField(label, value),
                        () => 0
                    );
                case DataTypeHandler.DataType.ListString:
                    return DisplayList(
                        currentValue as List<string>,
                        (label, value) => EditorGUILayout.TextField(label, value),
                        () => ""
                    );
                case DataTypeHandler.DataType.Null:
                    return EditorGUILayout.TextField(currentValue != null ? (string)currentValue : "");
                default:
                    return null;
            }
        }

        private static List<T> DisplayList<T>(List<T> list, Func<string, T, T> fieldEditor, Func<T> defaultValueCreator)
        {
            if (list == null)
            {
                list = new List<T>();
            }

            // Display each element in the list
            for (int i = 0; i < list.Count; i++)
            {
                list[i] = fieldEditor($"Element {i}", list[i]);
            }

            // Buttons to add or remove elements
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Add Element"))
            {
                list.Add(defaultValueCreator()); // Add a default value
            }
            if (GUILayout.Button("Remove Element"))
            {
                if (list.Count > 0)
                {
                    list.RemoveAt(list.Count - 1); // Remove the last element
                }
            }
            EditorGUILayout.EndHorizontal();

            return list;
        }
    }
}
