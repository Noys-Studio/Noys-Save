using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Noys.Save
{
    public static class HelpersEditor
    {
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
                case DataTypeHandler.DataType.Bool:
                    return EditorGUILayout.Toggle(currentValue != null ? (bool)currentValue : false);
                case DataTypeHandler.DataType.String:
                    return EditorGUILayout.TextField(currentValue != null ? (string)currentValue : "");
                case DataTypeHandler.DataType.DateTime:
                    string dateTimeStr = currentValue != null ? ((DateTime)currentValue).ToString("o") : DateTime.Now.ToString("o");
                    string newDateTimeStr = EditorGUILayout.TextField(dateTimeStr);
                    return DateTime.TryParse(newDateTimeStr, out DateTime result) ? result : DateTime.Now;
                case DataTypeHandler.DataType.ListInt:
                    return DisplayListOfInts(currentValue as List<int>);
                case DataTypeHandler.DataType.Null:
                    return EditorGUILayout.TextField(currentValue != null ? (string)currentValue : "");
                default:
                    return null;
            }
        }

        private static List<int> DisplayListOfInts(List<int> list)
        {
            if (list == null)
            {
                list = new List<int>();
            }

            // Display each element in the list
            for (int i = 0; i < list.Count; i++)
            {
                list[i] = EditorGUILayout.IntField($"Element {i}", list[i]);
            }

            // Buttons to add or remove elements
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Add Element"))
            {
                list.Add(0); // Add a default int (0)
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
