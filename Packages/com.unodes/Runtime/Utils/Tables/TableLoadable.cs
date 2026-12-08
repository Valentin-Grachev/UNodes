using System.Collections.Generic;
using UnityEngine;


namespace UNodes
{
    public abstract class TableLoadable : ScriptableObject
    {
        public abstract void LoadData(Dictionary<string, Table> tables);

    }
}


