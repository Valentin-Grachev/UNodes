using System;
using UNodes;

public class Bootstrap : BaseBootstrap
{
    public override string GetBuildConfigurationSymbol()
    {
        return string.Empty;
    }

    public override void Run(Action onCompleted)
    {
        onCompleted?.Invoke();
    }
}

