using System;
using Cysharp.Threading.Tasks;
using UnityEngine.Audio;

#if GAMEPUSH
using GamePush;
#endif


namespace UNodes.GamePush
{
    public class GamePushAudioSystem : AudioSystem.Provider
    {
#if GAMEPUSH
        private const string MusicVolume = "MusicVolume";
        private const string SoundVolume = "SoundVolume";
        private const float MutedVolume = -80f;

        private AudioMixer _mixer;
        private float _originalMusicVolume;
        private float _originalSoundVolume;
        private bool? _appliedMusicEnabled;
        private bool? _appliedSoundEnabled;

        public override bool MusicIsEnabled
        {
            get => !GP_Sounds.IsMuted() && !GP_Sounds.IsMuted(SoundType.Music);
            set
            {
                if (!value) GP_Sounds.Mute(SoundType.Music);
                else GP_Sounds.Unmute(SoundType.Music);
            }
        }

        public override bool SoundIsEnabled
        {
            get => !GP_Sounds.IsMuted() && !GP_Sounds.IsMuted(SoundType.SFX);
            set
            {
                if (!value) GP_Sounds.Mute(SoundType.SFX);
                else GP_Sounds.Unmute(SoundType.SFX);
            }
        }

        public override async void Initialize(Action onInitialized)
        {
            var cancellationToken = destroyCancellationToken;
            await UniTask.NextFrame();
            if (await UniTask.WaitUntil(() => GP_Init.isReady, cancellationToken: cancellationToken)
                .SuppressCancellationThrow())
                return;

            _mixer = AudioMixer;
            if (!_mixer.GetFloat(MusicVolume, out _originalMusicVolume))
                throw new InvalidOperationException($"[GamePush Audio System] Audio mixer doesn't contain parameter \"{MusicVolume}\"");
            if (!_mixer.GetFloat(SoundVolume, out _originalSoundVolume))
                throw new InvalidOperationException($"[GamePush Audio System] Audio mixer doesn't contain parameter \"{SoundVolume}\"");

            GP_Sounds.OnMute += ApplySoundSettings;
            GP_Sounds.OnUnmute += ApplySoundSettings;
            GP_Sounds.OnMuteMusic += ApplySoundSettings;
            GP_Sounds.OnUnmuteMusic += ApplySoundSettings;
            GP_Sounds.OnMuteSFX += ApplySoundSettings;
            GP_Sounds.OnUnmuteSFX += ApplySoundSettings;

            ApplySoundSettings();
            onInitialized?.Invoke();
        }

        private void OnDestroy()
        {
            GP_Sounds.OnMute -= ApplySoundSettings;
            GP_Sounds.OnUnmute -= ApplySoundSettings;
            GP_Sounds.OnMuteMusic -= ApplySoundSettings;
            GP_Sounds.OnUnmuteMusic -= ApplySoundSettings;
            GP_Sounds.OnMuteSFX -= ApplySoundSettings;
            GP_Sounds.OnUnmuteSFX -= ApplySoundSettings;
        }

        private void ApplySoundSettings()
        {
            bool musicChanged = ApplyVolume(MusicVolume, _originalMusicVolume, MusicIsEnabled, ref _appliedMusicEnabled);
            bool soundChanged = ApplyVolume(SoundVolume, _originalSoundVolume, SoundIsEnabled, ref _appliedSoundEnabled);

            if (musicChanged) InvokeMusicChanged();
            if (soundChanged) InvokeSoundChanged();
        }

        private bool ApplyVolume(string parameter, float originalVolume, bool enabled, ref bool? appliedEnabled)
        {
            if (appliedEnabled == enabled) return false;

            _mixer.SetFloat(parameter, enabled ? originalVolume : MutedVolume);
            bool changed = appliedEnabled.HasValue;
            appliedEnabled = enabled;
            return changed;
        }
#else
        public override bool MusicIsEnabled 
        { 
            get => throw new NotImplementedException(); 
            set => throw new NotImplementedException(); 
        }
        public override bool SoundIsEnabled 
        { 
            get => throw new NotImplementedException(); 
            set => throw new NotImplementedException(); 
        }

        public override void Initialize(Action onInitialized) => throw new NotImplementedException();

#endif

    }
}
