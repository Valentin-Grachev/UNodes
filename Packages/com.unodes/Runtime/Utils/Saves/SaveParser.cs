using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using UnityEngine;

namespace UNodes
{
    public interface ISaveable
    {
        public string ToSaveString();
        public void ParseSaveString(string saveString);

    }


    public static class SaveParser
    {
        private static readonly CultureInfo CULTURE = CultureInfo.InvariantCulture;


        public static string GetSave(this Dictionary<string, string> saveData, string key)
            => saveData.GetValueOrDefault(key, string.Empty);


        public static string ToString(int value) => value.ToString(CULTURE);
        public static int ToInt(string saveString, int defaultValue = default)
        {
            if (string.IsNullOrWhiteSpace(saveString)) return defaultValue;
            return int.Parse(saveString, CULTURE);
        }

        public static string ToString(Enum value) => value.ToString("D");
        public static T ToEnum<T>(string saveString, T defaultValue = default) where T : struct, Enum
        {
            if (string.IsNullOrWhiteSpace(saveString)) return defaultValue;
            return Enum.Parse<T>(saveString);
        }


        public static string ToString(bool value) => value ? "1" : "0";
        public static bool ToBool(string saveString, bool defaultValue = false)
        {
            if (string.IsNullOrWhiteSpace(saveString)) return defaultValue;
            return saveString == "0" ? false : true;
        }


        public static string ToString(ISaveable saveable) => saveable.ToSaveString();
        public static T ToSaveable<T>(string saveString) where T : ISaveable, new()
        {
            var saveable = new T();
            saveable.ParseSaveString(saveString);
            return saveable;
        }


        public static string ToString(DateTime value) => value.Ticks.ToString(CULTURE);
        public static DateTime ToDateTime(string saveString, DateTime defaultValue = default)
        {
            if (string.IsNullOrWhiteSpace(saveString)) return defaultValue;
            return new DateTime(long.Parse(saveString, CULTURE));
        }

        public static string ToString(TimeSpan value) => value.Ticks.ToString(CULTURE);
        public static TimeSpan ToTimeSpan(string saveString, TimeSpan defaultValue = default)
        {
            if (string.IsNullOrWhiteSpace(saveString)) return defaultValue;
            return new TimeSpan(long.Parse(saveString, CULTURE));
        }


        public static Vector2 ToVector2(string saveString, char separator)
        {
            if (string.IsNullOrWhiteSpace(saveString)) return Vector2.zero;
            string[] parts = saveString.Split(separator);
            return new Vector2(float.Parse(parts[0], CULTURE), float.Parse(parts[1], CULTURE));
        }

        public static string ToString(Vector2 value, char separator)
            => string.Join(separator.ToString(), value.x.ToString("R", CULTURE), value.y.ToString("R", CULTURE));


        public static Vector3 ToVector3(string saveString, char separator)
        {
            if (string.IsNullOrWhiteSpace(saveString)) return Vector3.zero;
            string[] parts = saveString.Split(separator);
            return new Vector3(float.Parse(parts[0], CULTURE), float.Parse(parts[1], CULTURE), float.Parse(parts[2], CULTURE));
        }

        public static string ToString(Vector3 value, char separator)
            => string.Join(separator.ToString(), value.x.ToString("R", CULTURE), value.y.ToString("R", CULTURE), value.z.ToString("R", CULTURE));

        public static Vector2Int ToVector2Int(string saveString, char separator)
        {
            if (string.IsNullOrWhiteSpace(saveString)) return Vector2Int.zero;
            string[] parts = saveString.Split(separator);
            return new Vector2Int(int.Parse(parts[0], CULTURE), int.Parse(parts[1], CULTURE));
        }

        public static string ToString(Vector2Int value, char separator)
            => string.Join(separator.ToString(), value.x.ToString(CULTURE), value.y.ToString(CULTURE));


        public static Vector3Int ToVector3Int(string saveString, char separator)
        {
            if (string.IsNullOrWhiteSpace(saveString)) return Vector3Int.zero;
            string[] parts = saveString.Split(separator);
            return new Vector3Int(int.Parse(parts[0], CULTURE), int.Parse(parts[1], CULTURE), int.Parse(parts[2], CULTURE));
        }

        public static string ToString(Vector3Int value, char separator)
            => string.Join(separator.ToString(), value.x.ToString(CULTURE), value.y.ToString(CULTURE), value.z.ToString(CULTURE));



        public static List<T> ToList<T>(string saveString, Func<string, T> valueParser, char separator)
        {
            if (string.IsNullOrEmpty(saveString))
                return new List<T>();

            string[] values = saveString.Split(separator);
            List<T> list = new List<T>(values.Length);

            foreach (string value in values)
                list.Add(valueParser(value));

            return list;
        }

        public static string ToString<T>(List<T> list, Func<T, string> valueParser, char separator)
        {
            if (list == null || list.Count == 0)
                return string.Empty;

            return string.Join(separator.ToString(), list.Select(valueParser));
        }



        public static Dictionary<TKey, TValue> ToDictionary<TKey, TValue>(
            string saveString, Func<string, TKey> keyParser, Func<string, TValue> valueParser,
            char keyValueSeparator, char pairSeparator)
        {
            var dictionary = new Dictionary<TKey, TValue>();
            if (string.IsNullOrEmpty(saveString)) return dictionary;

            foreach (string pair in saveString.Split(pairSeparator))
            {
                int separatorIndex = pair.IndexOf(keyValueSeparator);

                if (separatorIndex < 0)
                    throw new FormatException($"Invalid pair: {pair}");

                string key = pair.Substring(0, separatorIndex);
                string value = pair.Substring(separatorIndex + 1);

                dictionary.Add(keyParser(key), valueParser(value));
            }

            return dictionary;
        }

        public static string ToString<TKey, TValue>(Dictionary<TKey, TValue> dictionary,
            Func<TKey, string> keyParser, Func<TValue, string> valueParser, char keyValueSeparator, char pairSeparator)
        {
            if (dictionary == null || dictionary.Count == 0)
                return string.Empty;

            var builder = new StringBuilder();

            foreach (var pair in dictionary)
            {
                if (builder.Length > 0)
                    builder.Append(pairSeparator);

                builder.Append(keyParser(pair.Key));
                builder.Append(keyValueSeparator);
                builder.Append(valueParser(pair.Value));
            }

            return builder.ToString();
        }



    }
}
