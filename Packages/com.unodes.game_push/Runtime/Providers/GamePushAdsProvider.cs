using System;
using Cysharp.Threading.Tasks;

#if GAMEPUSH
using GamePush;
#endif

namespace UNodes.GamePush
{
    public class GamePushAdsProvider : Ads.Provider
    {
#if GAMEPUSH
        public override bool IsSupportRewarded => GP_Ads.IsRewardedAvailable();
        public override bool IsSupportInterstitial => GP_Ads.IsFullscreenAvailable();
        public override bool IsAdBlock => GP_Ads.IsAdblockEnabled();

        public override async void Initialize(Action onInitialized)
        {
            await UniTask.WaitUntil(() => GP_Init.isReady);
            onInitialized?.Invoke();
        }

        public override void SetBanner(bool isActive)
        {
            if (isActive) GP_Ads.ShowSticky();
            else GP_Ads.CloseSticky();
        }

        public override void ShowInterstitial(Action<bool> onHandled = null)
        {
            GP_Ads.ShowFullscreen(onFullscreenClose: 
                (success) => onHandled?.Invoke(success));
        }

        public override void ShowRewarded(Action<bool> onHandled = null)
        {
            GP_Ads.ShowRewarded(
                onRewardedClose: (success) => onHandled?.Invoke(success));
        }

#else
        public override bool IsSupportRewarded => throw new NotImplementedException();
        public override bool IsSupportInterstitial => throw new NotImplementedException();
        public override bool IsAdBlock => throw new NotImplementedException();
        public override void Initialize(Action onInitialized) => throw new NotImplementedException();
        public override void SetBanner(bool isActive) => throw new NotImplementedException();
        public override void ShowInterstitial(Action<bool> onHandled = null) => throw new NotImplementedException();
        public override void ShowRewarded(Action<bool> onHandled = null) => throw new NotImplementedException();
#endif

    }
}
