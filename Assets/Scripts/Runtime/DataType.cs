using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Noys.Save
{
    public static class EnumDataType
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
                return DataType.Int;
            if (incomingType == typeof(double))
                return DataType.Int;
            if (incomingType == typeof(bool))
                return DataType.Int;
            if (incomingType == typeof(string))
                return DataType.Int;
            if (incomingType == typeof(DateTime))
                return DataType.Int;
            if (incomingType == typeof(List<int>))
                return DataType.Int;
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

        public static object GetDefaultValueForDataType(EnumDataType.DataType dataType)
        {
            switch (dataType)
            {
                case EnumDataType.DataType.Int:
                    return new int();
                case EnumDataType.DataType.Float:
                    return new float();
                case EnumDataType.DataType.Double:
                    return new double();
                case EnumDataType.DataType.Bool:
                    return new bool();
                case EnumDataType.DataType.String:
                    return string.Empty;
                case EnumDataType.DataType.DateTime:
                    return DateTime.Now;
                case EnumDataType.DataType.ListInt:
                    return new List<int>();
                case EnumDataType.DataType.Null:
                    return string.Empty;
                default:
                    return null;
            }
        }
    }
}
