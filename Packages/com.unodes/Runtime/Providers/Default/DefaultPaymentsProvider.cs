using System;
using System.Collections.Generic;


namespace UNodes.Providers.Default
{
    public class DefaultPaymentsProvider : Payments.Provider
    {
        public override bool IsSupportPayments => false;

        public override void DeletePurchases(Action<bool> onHandled)
            => onHandled?.Invoke(true);

        public override List<string> GetNonHandledProducts() => new List<string>();

        public override string GetPriceText(string productKey)
            => $"Missing";

        public override void HandleSuccessReward(string productKey) { }

        public override void Initialize(Action onInitialized)
            => onInitialized?.Invoke();

        public override void Purchase(string productKey, Action<bool> onHandled)
            => onHandled?.Invoke(false);


    }
}

