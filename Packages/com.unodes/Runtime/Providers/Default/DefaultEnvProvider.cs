using System;

namespace UNodes.Providers.Default
{
    public class DefaultEnvProvider : Env.Provider
    {
        public override void Initialize(Action onInitialized)
            => onInitialized?.Invoke();

        public override DateTime GetServerTime() => DateTime.UtcNow;

        public override string PlatformName => "Default";
        public override bool IsMobile => false;
        public override bool IsDesktop => true;
        public override Language DeviceLanguage => Language.English;
        
    }
}

