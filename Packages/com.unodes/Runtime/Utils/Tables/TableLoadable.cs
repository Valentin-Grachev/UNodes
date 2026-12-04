using System.Collections.Generic;
using UnityEngine;
using UNodes.Data;


namespace UNodes
{
    public abstract class TableLoadable : ScriptableObject
    {
        public abstract void LoadData(Dictionary<TableKey, Table> tables);

    }
}


