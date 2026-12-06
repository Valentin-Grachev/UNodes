using UnityEngine;

namespace UNodes
{
    public abstract class ResourceConfig<T> : ScriptableObject where T : ResourceConfig<T>
    {
        private static T _inst = null;
        public static T Inst => _inst ??= Resources.Load<T>(nameof(T).Replace("Config", string.Empty));
    }
}
