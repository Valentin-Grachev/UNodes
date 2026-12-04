using System.Collections.Generic;
using UNodes.Data;

namespace UNodes
{
    public enum Column 
    { 
        A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P, Q, R, S, T, U, V, W, X, Y, Z
    }

    public class Table
    {
        public readonly List<List<string>> Cells;
        public readonly TableKey Key;
        public int Rows => Cells.Count;
        public int Columns => Cells[0].Count;


        public Table(TableKey key, string csvData)
        {
            Key = key;
            Cells = CsvParcer.Parce(csvData);
        }

    }
}



