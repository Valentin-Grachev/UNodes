using System.Collections.Generic;
using UnityEngine;
using UNodes.Extensions;

public class Test : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(new List<int>
        {
            1, 2, 3, 4, 5, 6, 7
        }.ToSaveString(value => value.ToSaveString()));

        Debug.Log(new Dictionary<string, int>
        {
            { "asf", 1 }, { "aboba", 2 }, { "ele", 23 }
        }.ToSaveString(key => key, value => value.ToSaveString()));



    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
