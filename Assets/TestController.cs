using UnityEngine;
using UNodes;

public class TestController : Service<TestController>, IUpdateHandler
{
    void IUpdateHandler.Update()
    {
        Debug.Log("Test");
    }
}
