using System;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;
using UNodes.Data;


namespace UNodes
{

    [CreateAssetMenu(menuName = "UNodes/Tables", fileName = "Tables")]
    public class TableManager : ScriptableObject
    {
        [Serializable] private class TableInfo
        {
            [field: SerializeField] public TableKey Key { get; private set; }

            [SerializeField] private string _webId;
            [SerializeField] private string _gid;
            [SerializeField] private bool _open;

            private const string OPEN_URL_TEMPLATE = "https://docs.google.com/spreadsheets/d/*/edit";
            private const string LOAD_URL_TEMPLATE = "https://docs.google.com/spreadsheets/d/*/export?format=csv";

            public string OpenUrl => OPEN_URL_TEMPLATE.Replace("*", _webId) + "#gid=" + _gid;
            public string LoadUrl => LOAD_URL_TEMPLATE.Replace("*", _webId) + "&gid=" + _gid;


            public void IfOpen()
            {
                if (!_open) return;

                _open = false;
                Application.OpenURL(OpenUrl);
            }

        }

        [SerializeField] private List<TableInfo> _tableInfos;
        [SerializeField] private List<TableLoadable> _loadables;

        private Dictionary<TableKey, Table> _tablesDictionary;


        [Button("Request Data")]
        private void HandleRequestTablesData() => RequestTablesData();




        private void RequestTablesData(Action onCompleted = null)
        {
            if (_tableInfos.Count == 0)
            {
                onCompleted?.Invoke();
                return;
            }

            var tables = new Dictionary<TableKey, Table>();
            int loadingTables = _tableInfos.Count;
            bool success = true;

            int processingTables = _tableInfos.Count;

            foreach (TableInfo tableInfo in _tableInfos)
            {
                RequestCsvText(tableInfo.LoadUrl, (tableSuccess, csvText) =>
                {
                    success &= tableSuccess;
                    if (success) tables.Add(tableInfo.Key, new Table(tableInfo.Key, csvText));

                    processingTables--;

                    if (processingTables == 0)
                    {
                        if (success)
                        {
                            success &= LoadTableDataToAssets(tables);

                            if (success) Debug.Log("[Tables] Data loading: SUCCESS");
                            else Debug.LogError("[Tables] Data loading: ERROR");
                        }
                        else
                        {
                            Debug.LogError("[Tables] Data loading: ERROR");
                        }

                        onCompleted?.Invoke();
                    }

                });
            }

            
        }


        private void RequestCsvText(string loadUrl, Action<bool, string> onCompleted = null)
        {
            var request = UnityWebRequest.Get(loadUrl);
            var operation = request.SendWebRequest();

            operation.completed += _ =>
            {
                using (request)
                {
                    if (request.result == UnityWebRequest.Result.Success)
                    {
                        string csvText = request.downloadHandler.text;
                        onCompleted?.Invoke(true, csvText);
                    }
                    else
                    {
                        Debug.LogError(request.error);
                        onCompleted?.Invoke(false, string.Empty);
                    }
                }
            };
        }


        private bool LoadTableDataToAssets(Dictionary<TableKey, Table> tables)
        {
            bool success = true;

            foreach (var loadable in _loadables)
            {
#if UNITY_EDITOR
                EditorUtility.SetDirty(loadable);
                string snapshot = EditorJsonUtility.ToJson(loadable);
#endif

                try { loadable.LoadData(tables); }
                catch (Exception exception) 
                {
#if UNITY_EDITOR
                    EditorJsonUtility.FromJsonOverwrite(snapshot, loadable);
#endif

                    Debug.LogError($"[Tables] Error while parsing: {loadable.name}." +
                        $"\nMessage: {exception.Message}" +
                        $"\nSource: {exception.Source}");

                    success = false;
                }
            }

#if UNITY_EDITOR
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
#endif

            return success;
        }


        private void OnValidate()
        {
            foreach (var tableInfo in _tableInfos)
                tableInfo.IfOpen();
        }

    }

}



