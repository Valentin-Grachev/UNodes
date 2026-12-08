using System;
using System.Collections.Generic;
using UnityEngine;
using UNodes.Extensions;

namespace UNodes
{
    public abstract class BaseSaveData : MonoBehaviour
    {
        private static BaseSaveData _handler;

        public static bool NoAdsIsPurchased;
        public static bool GameWasRated;
        public static DateTime SaveTime;

        private const string NO_ADS_IS_PURCHASED = "_noAds";
        private const string GAME_WAS_RATED = "_gameRated";
        public const string SAVE_TIME = "_saveTime";


        public static void SetHandler(BaseSaveData handler) => _handler = handler;


        protected abstract Dictionary<string, string> GetSaveData();
        protected abstract void RestoreFromSaveData(Dictionary<string, string> saveData);


        public static Dictionary<string, string> GetSaveDataStatic()
        {
            var saveData = new Dictionary<string, string>
            {
                { NO_ADS_IS_PURCHASED, NoAdsIsPurchased.ToSaveString() },
                { GAME_WAS_RATED, GameWasRated.ToSaveString() },
                { SAVE_TIME, SaveTime.ToSaveString() },
            };

            foreach (var data in _handler.GetSaveData())
                saveData.Add(data.Key, data.Value);

            return saveData;
        }

        public static void RestoreFromSaveDataStatic(Dictionary<string, string> saveData)
        {
            NoAdsIsPurchased = saveData.GetValueOrDefault(NO_ADS_IS_PURCHASED, "0").SaveStringToBool();
            GameWasRated = saveData.GetValueOrDefault(GAME_WAS_RATED, "0").SaveStringToBool();
            SaveTime = saveData.GetValueOrDefault(SAVE_TIME, "0").SaveStringToDateTime();

            _handler.RestoreFromSaveData(saveData);
        }

    }
}
