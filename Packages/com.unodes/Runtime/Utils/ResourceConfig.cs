using UnityEngine;

namespace UNodes
{
    public abstract class ResourceConfig<T> : ScriptableObject where T : ResourceConfig<T>
    {
        private static T _config = null;
        public static T Config => _config ??= Resources.Load<T>(typeof(T).Name.Replace("Config", string.Empty));
    }
}
