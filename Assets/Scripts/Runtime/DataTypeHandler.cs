using System;
using System.Collections;
using System.Collections.Generic;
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

        public static string ConvertObjectToString(object value, DataType dataType)
        {
            switch (dataType)
            {
                case DataType.ListInt:
                    List<int> listInt = value as List<int>;
                    if (listInt != null)
                    {
                        return String.Join("|", listInt);
                    }
                    return String.Empty;
                case DataType.ListString:
                    List<string> listString = value as List<string>;
                    if (listString != null )
                    {
                        return String.Join("|", listString);
                    }
                    return String.Empty;
                default:
                    return value.ToString();
            }
        }

        public static T ConvertStringToType<T>(string value)
        {
            object result;
            if (typeof(T) == typeof(List<int>))
            {
                result = value.Split('|').Select(int.Parse).ToList();
            }
            else if (typeof(T) == typeof(List<string>))
            {
                result = value.Split('|').Select((x) => x.ToString()).ToList();
            }
            else
            {
                result = Convert.ChangeType(value, typeof(T));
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
