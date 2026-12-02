using System;
using Cysharp.Threading.Tasks;

#if GAMEPUSH
using GamePush;
#endif

namespace UNodes.GamePush
{
    public class GamePushMarkingProvider : Marking.Provider
    {
#if GAMEPUSH
        public async override void Initialize(Action onInitialized)
        {
            await UniTask.WaitUntil(() => GP_Init.isReady);
            onInitialized?.Invoke();
        }

        public override void GameplayReady() => GP_Game.GameReady();

        public override void GameplayStart() => GP_Game.GameplayStart();

        public override void GameplayPause() => GP_Game.GameplayStop();
#else
        public override void Initialize(Action onInitialized) => throw new NotImplementedException();
        public override void GameplayReady() => throw new NotImplementedException();
        public override void GameplayStart() => throw new NotImplementedException();
        public override void GameplayPause() => throw new NotImplementedException();
#endif
    }
}
