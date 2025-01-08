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
        }

        public static DataType GetEnumFromType<T>(T type)
        {
            Type incomingType = typeof(T);

            if (incomingType == typeof(int))
                return DataType.Int;
            if (incomingType == typeof(float))
                return DataType.Float;
            if (incomingType == typeof(double))
                return DataType.Double;
            if (incomingType == typeof(bool))
                return DataType.Bool;
            if (incomingType == typeof(string))
                return DataType.String;
            if (incomingType == typeof(DateTime))
                return DataType.DateTime;
            if (incomingType == typeof(List<int>))
                return DataType.ListInt;
            return DataType.Null;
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
                case DataType.Bool:
                    return typeof(bool);
                case DataType.String:
                    return typeof(string);
                case DataType.DateTime:
                    return typeof(DateTime);
                case DataType.ListInt:
                    return typeof(List<int>);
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
                case DataType.Bool:
                    return new bool();
                case DataType.String:
                    return string.Empty;
                case DataType.DateTime:
                    return DateTime.Now;
                case DataType.ListInt:
                    return new List<int>();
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
                    List<int> list = value as List<int>;
                    if (list != null)
                    {
                        return String.Join(",", list);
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
                result = value.Split(',').Select(int.Parse).ToList();
            }
            else
            {
                result = Convert.ChangeType(value, typeof(T));
            }

            return (T)result;
        }

    }
}
