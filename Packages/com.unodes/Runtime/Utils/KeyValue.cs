using System;
using System.Collections.Generic;

namespace UNodes
{
    [Serializable] public struct KeyValue<T1, T2>
    {
        public T1 Key;
        public T2 Value;
    }



    public static class ListKeyValueExtensions
    {
        public static T2 Get<T1, T2>(this IReadOnlyList<KeyValue<T1, T2>> list, T1 key)
        {
            var comparer = EqualityComparer<T1>.Default;

            for (int i = 0; i < list.Count; i++)
            {
                if (comparer.Equals(list[i].Key, key))
                    return list[i].Value;
            }

            throw new KeyNotFoundException($"Key '{key}' not found.");
        }
    }






}
