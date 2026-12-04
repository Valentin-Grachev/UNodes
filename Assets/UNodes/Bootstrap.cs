using System;


namespace UNodes.Project
{
    public class Bootstrap : BaseBootstrap
    {
        public override void Run(Action onCompleted)
        {
            onCompleted?.Invoke();
        }
    }
}


