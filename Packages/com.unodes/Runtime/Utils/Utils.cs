using System;
using System.Collections.Generic;

namespace UNodes
{
    public static class Utils
    {
        public static List<T> GetEnumTypes<T>() where T : Enum
        {
            return new List<T>((T[])Enum.GetValues(typeof(T)));
        }


    }
}
