using System;
using System.Collections.Generic;
using UnityEngine;

namespace UNodes
{
    public static class ListExtensions
    {
        public static T GetRandom<T>(this IReadOnlyList<T> list, System.Random random = null)
        {
            int index = random != null ? 
                random.Next(0, list.Count) : UnityEngine.Random.Range(0, list.Count);

            return list[index];
        }

        public static void Shuffle<T>(this List<T> list, System.Random random = null)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = random != null ? random.Next(0, i + 1) : UnityEngine.Random.Range(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }


        public static T FindOrException<T>(this IReadOnlyList<T> list, Predicate<T> predicate)
        {
            for (int i = 0; i < list.Count; i++)
            {
                T item = list[i];
                if (predicate(item)) return item;
            }

            throw new InvalidOperationException("List does not contain the element!");
        }

        public static bool TryFind<T>(this IReadOnlyList<T> list, Predicate<T> predicate, out T result)
        {
            for (int i = 0; i < list.Count; i++)
            {
                T item = list[i];

                if (predicate(item))
                {
                    result = item;
                    return true;
                }
            }

            result = default;
            return false;
        }


        public static T GetOrDefault<T>(this IReadOnlyList<T> list, int index, T defaultValue = default)
            => index < list.Count ? list[index] : defaultValue;

        public static void SetOrExpand<T>(this List<T> list, int index, T value, T defaultValue = default)
        {
            while (index >= list.Count) list.Add(defaultValue);
            list[index] = value;
        }


        public static void AddUnique<T>(this List<T> list, T item)
        {
            if (list.Contains(item)) return;
            list.Add(item);
        }

    }


    public static class VectorExtensions
    {
        public static Vector2 SetX(this Vector2 vector, float value)
            => new Vector2(value, vector.y);

        public static Vector2 SetY(this Vector2 vector, float value)
            => new Vector2(vector.x, value);

        public static Vector3 SetX(this Vector3 vector, float value)
        => new Vector3(value, vector.y, vector.z);

        public static Vector3 SetY(this Vector3 vector, float value)
            => new Vector3(vector.x, value, vector.z);

        public static Vector3 SetZ(this Vector3 vector, float value)
            => new Vector3(vector.x, vector.y, value);

        public static Color SetAlpha(this Color color, float value)
            => new Color(color.r, color.g, color.b, value);

    }


    public static class GameObjectExtensions
    {
        public static void DestroyChildren(this Transform transform)
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
                UnityEngine.Object.Destroy(transform.GetChild(i).gameObject);
        }
    }





    public static class ParseExtensions
    {
        public static T ToEnum<T>(this string enumString) where T : Enum
            => (T)Enum.Parse(typeof(T), enumString);
    }


}
