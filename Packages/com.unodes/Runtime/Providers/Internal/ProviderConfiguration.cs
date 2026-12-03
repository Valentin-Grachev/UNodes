using NaughtyAttributes;
using UnityEngine;
using UNodes.Data;
using UNodes.Providers.Default;


namespace UNodes.Providers
{
    public class ProviderConfiguration : MonoBehaviour
    {
        [field: SerializeField] public ConfigKey ConfigKey { get; private set; }

        [HorizontalLine]
        [SerializeField] private EnableValue<float> _localAutosaveIntervalSec = new()
        {
            enabled = true,
            value = 1f
        };

        [SerializeField] private EnableValue<float> _cloudAutosaveIntervalSec = new()
        {
            enabled = false,
            value = 60f
        };

        [field: SerializeField] public bool ShowBannerOnStart { get; private set; } = true;
        [field: SerializeField] public bool HideBannerIfNoAdsPurchased { get; private set; } = true;

        [field: SerializeField] public int InterstitialCooldownSec { get; private set; } = 60;



        [HorizontalLine]
        [SerializeField] private EnableValue<Env.Provider> _envProvider;
        [SerializeField] private EnableValue<Ads.Provider> _adsProvider;
        [SerializeField] private EnableValue<CloudSaves.Provider> _cloudSavesProvider;
        [SerializeField] private EnableValue<Payments.Provider> _paymentsProvider;
        [SerializeField] private EnableValue<Socials.Provider> _socialsProvider;
        [SerializeField] private EnableValue<Marking.Provider> _markingProvider;
        [SerializeField] private EnableValue<AudioSystem.Provider> _audioSystemProvider;


        public float LocalAutosaveIntervalSec => _localAutosaveIntervalSec.enabled ?
            _localAutosaveIntervalSec.value : float.PositiveInfinity;

        public float CloudAutosaveIntervalSec => _cloudAutosaveIntervalSec.enabled ?
            _cloudAutosaveIntervalSec.value : float.PositiveInfinity;

        public Env.Provider EnvProvider => _envProvider.enabled ? 
            _envProvider.value : GetOrCreateProvider<DefaultEnvProvider>();

        public Ads.Provider AdsProvider => _adsProvider.enabled ? 
            _adsProvider.value : GetOrCreateProvider<DefaultAdsProvider>();

        public Socials.Provider SocialsProvider => _socialsProvider.enabled ?
            _socialsProvider.value : GetOrCreateProvider<DefaultSocialsProvider>();

        public Payments.Provider PaymentsProvider => _paymentsProvider.enabled ? 
            _paymentsProvider.value : GetOrCreateProvider<DefaultPaymentsProvider>();

        public Marking.Provider MarkingProvider => _markingProvider.enabled ?
            _markingProvider.value : GetOrCreateProvider<DefaultMarkingProvider>();

        public CloudSaves.Provider CloudSavesProvider => _cloudSavesProvider.enabled ? 
            _cloudSavesProvider.value : GetOrCreateProvider<DefaultCloudSavesProvider>();

        public AudioSystem.Provider AudioSystemProvider => _audioSystemProvider.enabled ?
            _audioSystemProvider.value : GetOrCreateProvider<DefaultAudioSystemProvider>();



        private TProvider GetOrCreateProvider<TProvider>() where TProvider : CommonProvider
        {
            var provider = gameObject.GetComponent<TProvider>();
            return provider != null ? provider : gameObject.AddComponent<TProvider>();
        }


    }
}

