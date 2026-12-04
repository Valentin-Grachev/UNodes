using System;
using System.Collections.Generic;
using UnityEngine;
using UNodes.Data;


namespace UNodes
{
    [Serializable] public struct LanguageValue
    {
        public Language language;
        public string value;
    }

    [Serializable] public struct LoadableLanguage
    {
        public Language language;
        public Column column;
    }

    [Serializable] public struct Translation
    {
        public string key;
        public List<LanguageValue> values;
    }



    [CreateAssetMenu(menuName = "UNodes/Localization", fileName = "Localization")]
    public class LocalizationConfig : TableLoadable
    {
        [field: SerializeField] public Language DefaultLanguage { get; private set; }
        [field: SerializeField] public List<LoadableLanguage> SupportedLanguages { get; private set; }
        [field: SerializeField] public List<Translation> Translations { get; private set; }


        public override void LoadData(Dictionary<TableKey, Table> tables)
        {
            var table = tables[TableKey.Localization];

            Translations = new List<Translation>();

            for (int row = 2; row <= table.Rows; row++)
            {
                var values = new List<LanguageValue>();

                foreach (var loadableLanguage in SupportedLanguages)
                {
                    values.Add(new LanguageValue()
                    {
                        language = loadableLanguage.language,
                        value = table.Get(row, loadableLanguage.column),
                    });
                }

                Translations.Add(new Translation()
                {
                    key = table.Get(row, Column.A),
                    values = values,
                });
            }


        }
    }




}



