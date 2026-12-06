using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using System.Linq;

namespace Noys.Save
{
    public static class DataTypeHandler
    {
        public enum DataType
        {
            Null = 99,
            Int = 0,
            Float = 1,
            Double = 2,
            Bool = 3,
            String = 4,
            DateTime = 5,
            ListInt = 6,
            ListString = 7,
            Long = 8,
        }

        public static Type GetTypeFromEnum(DataType dataType)
        {
            switch (dataType)
            {
                case DataType.Int:
                    return typeof(int);
                case DataType.Float:
                    return typeof(float);
                case DataType.Double:
                    return typeof(double);
                case DataType.Long:
                    return typeof(long);
                case DataType.Bool:
                    return typeof(bool);
                case DataType.String:
                    return typeof(string);
                case DataType.DateTime:
                    return typeof(DateTime);
                case DataType.ListInt:
                    return typeof(List<int>);
                case DataType.ListString:
                    return typeof(List<string>);
                case DataType.Null:
                    return typeof(string);
            }

            return null;
        }

        public static object GetDefaultValueForDataType(DataTypeHandler.DataType dataType)
        {
            switch (dataType)
            {
                case DataType.Int:
                    return new int();
                case DataType.Float:
                    return new float();
                case DataType.Double:
                    return new double();
                case DataType.Long:
                    return new long();
                case DataType.Bool:
                    return new bool();
                case DataType.String:
                    return string.Empty;
                case DataType.DateTime:
                    return DateTime.Now;
                case DataType.ListInt:
                    return new List<int>();
                case DataType.ListString:
                    return new List<string>();
                case DataType.Null:
                    return string.Empty;
                default:
                    return null;
            }
        }

        // Values are always written and read with the invariant culture, so a save
        // file loads the same way whatever language the player's system uses.
        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

        // Lists are stored as JSON, e.g. {"Items":["a|b","c"]}. JsonUtility escapes any character
        // safely, and an empty list ({"Items":[]}) is different from a list with one empty string.
        [Serializable]
        private class IntListWrapper
        {
            public List<int> Items;
        }

        [Serializable]
        private class StringListWrapper
        {
            public List<string> Items;
        }

        /// <summary>
        /// True for the list types that load as an empty list when the stored value is empty.
        /// </summary>
        public static bool IsListType(Type type)
        {
            return type == typeof(List<int>) || type == typeof(List<string>);
        }

        public static string ConvertObjectToString(object value, DataType dataType)
        {
            switch (dataType)
            {
                case DataType.Float:
                    // "R" (round-trip) so the number loads back exactly.
                    return ((float)value).ToString("R", Invariant);
                case DataType.Double:
                    return ((double)value).ToString("R", Invariant);
                case DataType.DateTime:
                    // ISO 8601, e.g. 2026-12-05T14:30:00.0000000+01:00. Keeps full precision and the time zone.
                    return ((DateTime)value).ToString("o", Invariant);
                case DataType.ListInt:
                    return JsonUtility.ToJson(new IntListWrapper { Items = value as List<int> ?? new List<int>() });
                case DataType.ListString:
                    return JsonUtility.ToJson(new StringListWrapper { Items = value as List<string> ?? new List<string>() });
                default:
                    // Int, Long, Bool, String.
                    return Convert.ToString(value, Invariant);
            }
        }

        public static T ConvertStringToType<T>(string value)
        {
            object result;
            if (typeof(T) == typeof(List<int>))
            {
                // An empty value (e.g. an empty default) is an empty list.
                result = String.IsNullOrEmpty(value)
                    ? new List<int>()
                    : JsonUtility.FromJson<IntListWrapper>(value)?.Items ?? new List<int>();
            }
            else if (typeof(T) == typeof(List<string>))
            {
                result = String.IsNullOrEmpty(value)
                    ? new List<string>()
                    : JsonUtility.FromJson<StringListWrapper>(value)?.Items ?? new List<string>();
            }
            else if (typeof(T) == typeof(float))
            {
                result = float.Parse(value, NumberStyles.Float, Invariant);
            }
            else if (typeof(T) == typeof(double))
            {
                result = double.Parse(value, NumberStyles.Float, Invariant);
            }
            else if (typeof(T) == typeof(DateTime))
            {
                result = DateTime.ParseExact(value, "o", Invariant, DateTimeStyles.RoundtripKind);
            }
            else
            {
                // Int, Long, Bool, String.
                result = Convert.ChangeType(value, typeof(T), Invariant);
            }

            return (T)result;
        }

        public static List<string> ConvertGenericListToJsonStringList<T>(List<T> value)
        {
            try
            {
                List<string> strings = new();
                foreach (T item in value)
                {
                    strings.Add(JsonUtility.ToJson(item));
                }

                return strings;
            }
            catch
            {
                throw new InvalidOperationException($"Something went wrong while serializing list of {typeof(T)}.");
            }
        }

        public static List<T> ConvertJsonStringListToGenericList<T>(List<string> value)
        {
            try
            {
                List<T> genericList = new();
                foreach (string item in value)
                {
                    genericList.Add(JsonUtility.FromJson<T>(item));
                }

                return genericList;
            }
            catch
            {
                throw new InvalidOperationException($"Something went wrong while deserializing list of {typeof(T)}.");
            }
        }
    }
}
