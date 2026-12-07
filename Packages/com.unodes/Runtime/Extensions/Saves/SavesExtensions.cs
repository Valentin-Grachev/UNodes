using System;
using System.Collections.Generic;
using System.Globalization;

namespace UNodes.Extensions
{
    public static class SavesExtensions
    {
        public static string ToSaveString(this bool value) 
            => value ? "1" : "0";

        public static bool SaveStringToBool(this string data)
            => data == "0" ? false : true;

        public static string ToSaveString(this DateTime value)
            => value.Ticks.ToString(CultureInfo.InvariantCulture);

        public static DateTime SaveStringToDateTime(this string data)
            => new DateTime(long.Parse(data, CultureInfo.InvariantCulture));

        public static string ToSaveString(this int value)
            => value.ToString(CultureInfo.InvariantCulture);

        public static int SaveStringToInt(this string data)
            => int.Parse(data, CultureInfo.InvariantCulture);



        public static Dictionary<TKey, TValue> SaveStringToDictionary<TKey, TValue>(
            this string data, char keyValueSeparator, char pairSeparator, Func<string, TKey> keyParser, Func<string, TValue> valueParser)
        {
            var dictionary = new Dictionary<TKey, TValue>();
            if (string.IsNullOrEmpty(data)) return dictionary;

            foreach (string pair in data.Split(pairSeparator))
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





    }
}
