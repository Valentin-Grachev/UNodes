using System;
using System.Collections.Generic;
using UnityEngine;

namespace UNodes
{
    public abstract class BasePaymentHandler : MonoBehaviour
    {
        public abstract void ApplyPurchaseReward(string productKey);
    }

    public static class Payments
    {
        public abstract class Provider : CommonProvider
        {
            public abstract bool IsSupportPayments { get; }

            public abstract string GetPriceText(string productKey);
            public abstract void Purchase(string productKey, Action<bool> onHandled);
            public abstract List<string> GetNonHandledProducts();
            public abstract void DeletePurchases(Action<bool> onHandled);
            public abstract void HandleSuccessReward(string productKey);
        }

        public delegate void PaymentEvent(string productKey, bool success);
        public static event PaymentEvent OnPaymentHandled;


        private static Provider _provider;
        private static BasePaymentHandler _paymentHandler;


        public static void SetPaymentHandler(BasePaymentHandler paymentHandler) 
            => _paymentHandler = paymentHandler;

        public static void InitializeProvider(Provider provider, Action onInitialized)
            => provider.Initialize(onInitialized: () =>
            {
                _provider = provider;
                onInitialized?.Invoke();
            });

        public static bool IsSupportPayments => _provider.IsSupportPayments;

        public static string GetPriceText(string productKey) 
            => _provider.GetPriceText(productKey);

        public static void Purchase(string productKey, Action<bool> onHandled = null)
        {
            if (_provider.IsSupportPayments)
            {
                _provider.Purchase(productKey, onHandled: (success) =>
                {
                    if (success) 
                        HandlePayments(new (){ productKey });      

                    onHandled?.Invoke(success);
                    OnPaymentHandled?.Invoke(productKey, success);
                });
            }
            else
            {
                Debug.LogError("[Payments] Payments is not supported!");
                onHandled?.Invoke(false);
                OnPaymentHandled?.Invoke(productKey, false);
            }

            
        }

        public static List<string> GetNonHandledProducts() 
            => _provider.GetNonHandledProducts();

        public static void DeletePurchases(Action<bool> onHandled = null) 
            => _provider.DeletePurchases(onHandled);


        public static void HandlePayments(List<string> productKeys)
        {
            foreach (var productKey in productKeys)
                _paymentHandler.ApplyPurchaseReward(productKey);

            Saves.Commit();

            foreach (var productKey in productKeys)
                _provider.HandleSuccessReward(productKey);
        }
    }


    



}



