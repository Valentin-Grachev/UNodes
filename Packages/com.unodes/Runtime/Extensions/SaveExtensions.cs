using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;
using System.Text;

namespace UNodes
{
    public static class SaveExtensions
    {
        private static char DictionaryPairSeparator = '\u202F';
        private static char DictionaryKeyValueSeparator = '\u200B';
        private static char ListValueSeparator = '\u2009';
        private static char ListValueSeparator2 = '\u200A';

        private static readonly CultureInfo CULTURE = CultureInfo.InvariantCulture;


        public static T SaveStringToSaveable<T>(this string data) where T : ISaveable, new()
        {
            var saveable = new T();
            saveable.ParseSaveString(data);
            return saveable;
        }

        public static string ToSaveString(this bool value) => value ? "1" : "0";
        public static bool SaveStringToBool(this string data) => data == "0" ? false : true;


        public static string ToSaveString(this DateTime value) => value.Ticks.ToString(CULTURE);
        public static DateTime SaveStringToDateTime(this string data) => new DateTime(long.Parse(data, CULTURE));


        public static string ToSaveString(this int value) => value.ToString(CULTURE);
        public static int SaveStringToInt(this string data)=> int.Parse(data, CULTURE);


        public static List<T> SaveStringToList<T>(this string data, Func<string, T> valueParser, int innerLevel = 0)
        {
            if (string.IsNullOrEmpty(data))
                return new List<T>();

            char separator = innerLevel <= 0 ? ListValueSeparator : ListValueSeparator2;

            string[] values = data.Split(separator);
            List<T> list = new List<T>(values.Length);

            foreach (string value in values)
                list.Add(valueParser(value));

            return list;
        }

        public static string ToSaveString<T>(this List<T> list, Func<T, string> valueParser, int innerLevel = 0)
        {
            if (list == null || list.Count == 0)
                return string.Empty;

            char separator = innerLevel <= 0 ? ListValueSeparator : ListValueSeparator2;

            return string.Join(separator.ToString(), list.Select(valueParser));
        }




        public static Dictionary<TKey, TValue> SaveStringToDictionary<TKey, TValue>(
            this string data, Func<string, TKey> keyParser, Func<string, TValue> valueParser)
        {
            var dictionary = new Dictionary<TKey, TValue>();
            if (string.IsNullOrEmpty(data)) return dictionary;

            foreach (string pair in data.Split(DictionaryPairSeparator))
            {
                int separatorIndex = pair.IndexOf(DictionaryKeyValueSeparator);

                if (separatorIndex < 0)
                    throw new FormatException($"Invalid pair: {pair}");

                string key = pair.Substring(0, separatorIndex);
                string value = pair.Substring(separatorIndex + 1);

                dictionary.Add(keyParser(key), valueParser(value));
            }

            return dictionary;
        }

        public static string ToSaveString<TKey, TValue>(this Dictionary<TKey, TValue> dictionary,
            Func<TKey, string> keyParser, Func<TValue, string> valueParser)
        {
            if (dictionary == null || dictionary.Count == 0)
                return string.Empty;

            var builder = new StringBuilder();

            foreach (var pair in dictionary)
            {
                if (builder.Length > 0)
                    builder.Append(DictionaryPairSeparator);

                builder.Append(keyParser(pair.Key));
                builder.Append(DictionaryKeyValueSeparator);
                builder.Append(valueParser(pair.Value));
            }

            return builder.ToString();
        }

        public static Vector2 SaveDataToVector2(this string saveData, char separator = '_')
        {
            string[] parts = saveData.Split(separator);
            return new Vector2(float.Parse(parts[0], CULTURE), float.Parse(parts[1], CULTURE));
        }

        public static string ToSaveData(this Vector2 value, char separator = '_')
            => string.Join(separator.ToString(), value.x.ToString("R", CULTURE), value.y.ToString("R", CULTURE));


        public static Vector3 SaveDataToVector3(this string saveData, char separator = '_')
        {
            string[] parts = saveData.Split(separator);
            return new Vector3(float.Parse(parts[0], CULTURE), float.Parse(parts[1], CULTURE), float.Parse(parts[2], CULTURE));
        }

        public static string ToSaveData(this Vector3 value, char separator = '_')
            => string.Join(separator.ToString(), value.x.ToString("R", CULTURE), value.y.ToString("R", CULTURE), value.z.ToString("R", CULTURE));

        public static Vector2Int SaveDataToVector2Int(this string saveData, char separator = '_')
        {
            string[] parts = saveData.Split(separator);
            return new Vector2Int(int.Parse(parts[0], CULTURE), int.Parse(parts[1], CULTURE));
        }

        public static string ToSaveData(this Vector2Int value, char separator = '_')
            => string.Join(separator.ToString(), value.x.ToString(CULTURE), value.y.ToString(CULTURE));


        public static Vector3Int SaveDataToVector3Int(this string saveData, char separator = '_')
        {
            string[] parts = saveData.Split(separator);
            return new Vector3Int(int.Parse(parts[0], CULTURE), int.Parse(parts[1], CULTURE), int.Parse(parts[2], CULTURE));
        }

        public static string ToSaveData(this Vector3Int value, char separator = '_')
            => string.Join(separator.ToString(), value.x.ToString(CULTURE), value.y.ToString(CULTURE), value.z.ToString(CULTURE));



    }
}
