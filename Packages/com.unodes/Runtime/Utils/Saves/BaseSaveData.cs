using System;
using System.Collections.Generic;
using UnityEngine;

namespace UNodes
{
    public abstract class BaseSaveData : MonoBehaviour
    {
        private static BaseSaveData _handler;

        public static bool NoAdsIsPurchased;
        public static bool GameWasRated;
        public static DateTime SaveTime;


        public static void SetHandler(BaseSaveData handler) => _handler = handler;


        protected abstract Dictionary<string, string> GetSaveData();
        protected abstract void RestoreFromSaveData(Dictionary<string, string> saveData);

        public static Dictionary<string, string> GetSaveDataStatic()
        {
            var saveData = new Dictionary<string, string>
            {
                { "_noAds", SaveParser.ToString(NoAdsIsPurchased) },
                { "_gameRated", SaveParser.ToString(GameWasRated) },
                { "_saveTime", SaveParser.ToString(SaveTime) },
            };

            foreach (var data in _handler.GetSaveData())
                saveData.Add(data.Key, data.Value);

            return saveData;
        }

        public static void RestoreFromSaveDataStatic(Dictionary<string, string> saveData)
        {
            NoAdsIsPurchased = SaveParser.ToBool(saveData.GetSave("_noAds"), false);
            GameWasRated = SaveParser.ToBool(saveData.GetSave("_gameRated"), false);
            SaveTime = SaveParser.ToDateTime(saveData.GetSave("_saveTime"), DateTime.MinValue);

            _handler.RestoreFromSaveData(saveData);
        }

    }
}
