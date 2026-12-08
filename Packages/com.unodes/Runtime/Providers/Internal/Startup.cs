using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UNodes.Providers;

namespace UNodes
{
    [DefaultExecutionOrder(-10000)]
    public class Startup : MonoBehaviour
    {
        public static event Action OnInitialized;
        public static bool IsInitialized { get; private set; } = false;
        public static Transform Container { get; private set; }

        private static bool _startupIsCreated = false;
        private static ProviderConfiguration _configuration;
        

        [SerializeField] private ProviderConfiguration _editorConfiguration;
        [SerializeField] private List<ProviderConfiguration> _buildConfigurations;
        [Space]
        [SerializeField] private BaseBootstrap _bootstrap;
        [SerializeField] private BasePaymentHandler _paymentHandler;
        [SerializeField] private BaseSaveData _saveData;
        [SerializeField] private BaseSaveEncoder _saveEncoder;
        [SerializeField] private RectTransform _defaultViewerContainer;
        



        private void Awake()
        {
            if (_startupIsCreated)
            {
                Destroy(gameObject);
                return;
            }

            Container = transform;

            SetActiveRootGameObjects(false);

            DontDestroyOnLoad(gameObject);
            _startupIsCreated = true;

            Initialize();
        }


        public void Initialize()
        {
            new ScreenState();
            ViewerSettings.SetDefaultContainer(_defaultViewerContainer);

            _configuration = Env.IsEditor ? _editorConfiguration : 
                _buildConfigurations.Find(config => config.Symbol == _bootstrap.GetBuildConfigurationSymbol());

            _configuration ??= Resources.Load<ProviderConfiguration>("DefaultConfiguration");
           
            BaseSaveData.SetHandler(_saveData);

            Saves.SetSaveEncoder(_saveEncoder);
            Saves.SetLocalAutosaveTimeInterval(_configuration.LocalAutosaveIntervalSec);
            Saves.SetCloudAutosaveTimeInterval(_configuration.CloudAutosaveIntervalSec);

            Ads.SetInterstitialCooldown(_configuration.InterstitialCooldownSec);

            int initProcessCount = 7;

            Env.InitializeProvider(_configuration.EnvProvider, OnProviderInitialized);
            Ads.InitializeProvider(_configuration.AdsProvider, OnProviderInitialized);
            Socials.InitializeProvider(_configuration.SocialsProvider, OnProviderInitialized);
            Marking.InitializeProvider(_configuration.MarkingProvider, OnProviderInitialized);
            CloudSaves.InitializeProvider(_configuration.CloudSavesProvider, OnProviderInitialized);
            Payments.InitializeProvider(_configuration.PaymentsProvider, OnProviderInitialized);
            AudioSystem.InitializeProvider(_configuration.AudioSystemProvider, OnProviderInitialized);


            void OnProviderInitialized()
            {
                initProcessCount--;
                if (initProcessCount == 0)
                {
                    OnAllProvidersInitialized();
                    _bootstrap.Run(onFinished: FinishInitialization);
                }
            }

        }


        private void OnAllProvidersInitialized()
        {
            Localization.Initialize(Env.DeviceLanguage);

            Saves.InitializeSaveData();
            GameTime.Initialize(BaseSaveData.SaveTime, Env.TimeNowUtc);

            if (Payments.IsSupportPayments)
            {
                var products = Payments.GetNonHandledProducts();

                if (products != null && products.Count > 0)
                    Payments.HandlePayments(products);
            }

            if (_configuration.ShowBannerOnStart)
            {
                bool needHideBanner = _configuration.HideBannerIfNoAdsPurchased && BaseSaveData.NoAdsIsPurchased;
                Ads.SetBanner(!needHideBanner);
            }

            Payments.OnPaymentHandled += OnPaymentHandled;
        }

        private void OnPaymentHandled(string productKey, bool success)
        {
            if (success && BaseSaveData.NoAdsIsPurchased && _configuration.HideBannerIfNoAdsPurchased)
                Ads.SetBanner(false);
        }

        private void FinishInitialization()
        {
            SetActiveRootGameObjects(true);

            IsInitialized = true;
            OnInitialized?.Invoke();

            LocatorManager.Start();

            Marking.GameplayReady();
        }


        private void Update()
        {
            if (!IsInitialized) return;

            LocatorManager.Update();
            ScreenState.Update();
        }

        private void FixedUpdate()
        {
            if (!IsInitialized) return;

            Saves.FixedUpdate();
            GameTime.FixedUpdate();
            LocatorManager.FixedUpdate();
        }



        private void SetActiveRootGameObjects(bool active)
        {
            foreach (var rootObject in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (rootObject != gameObject)
                    rootObject.SetActive(active);
            }

        }



    }
}


