using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

namespace My.Save
{
    /// <summary>
    /// JsonUtilityでListを保存するためのラッパークラス
    /// </summary>
    /// <typeparam name="T">リストの要素型</typeparam>
    [System.Serializable]
    public class ListWrapper<T>
    {
        /// <summary>
        /// 保存対象のリスト。
        /// </summary>
        public List<T> list = new();
    }

    /// <summary>
    /// JsonUtility で Dictionaryを保存するためのラッパークラス。
    /// </summary>
    /// <typeparam name="TKey">キーの型</typeparam>
    /// <typeparam name="TValue">値の型</typeparam>
    [System.Serializable]
    public class DictionaryWrapper<TKey, TValue>
    {
        /// <summary>Dictionary のキー一覧</summary>
        public List<TKey> keys = new();

        /// <summary>Dictionary の値一覧</summary>
        public List<TValue> values = new();

        /// <summary>
        /// keys と values から Dictionary を復元します。
        /// </summary>
        public Dictionary<TKey, TValue> ToDictionary()
        {
            var dict = new Dictionary<TKey, TValue>();
            for (int i = 0; i < keys.Count; i++)
                dict[keys[i]] = values[i];
            return dict;
        }

        /// <summary>
        /// Dictionary から keys と values を生成します。
        /// </summary>
        public void FromDictionary(Dictionary<TKey, TValue> dict)
        {
            keys = new List<TKey>(dict.Keys);
            values = new List<TValue>(dict.Values);
        }
    }

    /// <summary>
    /// JSON 保存・読み込みを行うユーティリティクラス。
    /// List と Dictionary は専用のラッパーを使って保存
    /// </summary>
    public static class JsonSaveUtils
    {
        /// <summary>
        /// 保存フォルダのパスの取得
        /// プラットフォームに応じて保存場所が変化
        /// </summary>
        private static string GetSaveFolder()
        {
#if UNITY_STANDALONE
            string root = Directory.GetParent(Application.dataPath).FullName;
            string folder = Path.Combine(root, "SaveData");
#else
            string folder = Path.Combine(Application.persistentDataPath, "SaveData");
#endif
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            return folder;
        }

        /// <summary>
        /// 保存ファイルのフルパスを生成
        /// </summary>
        private static string GetPath(string fileName)
        {
            return Path.Combine(GetSaveFolder(), fileName + ".json");
        }

        /// <summary>
        /// 同期の保存処理
        /// </summary>
        public static void Save<T>(string fileName, T data)
        {
            var type = typeof(T);

            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>))
            {
                var elemType = type.GetGenericArguments()[0];
                var method = typeof(JsonSaveUtils).GetMethod(nameof(SaveList)).MakeGenericMethod(elemType);
                method.Invoke(null, new object[] { fileName, data });
                return;
            }

            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Dictionary<,>))
            {
                var args = type.GetGenericArguments();
                var method = typeof(JsonSaveUtils).GetMethod(nameof(SaveDictionary)).MakeGenericMethod(args[0], args[1]);
                method.Invoke(null, new object[] { fileName, data });
                return;
            }

            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(GetPath(fileName), json);
        }

        /// <summary>
        /// 同期のLoad処理
        /// </summary>
        public static T Load<T>(string fileName) where T : new()
        {
            var type = typeof(T);

            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>))
            {
                var elemType = type.GetGenericArguments()[0];
                var method = typeof(JsonSaveUtils).GetMethod(nameof(LoadList)).MakeGenericMethod(elemType);
                return (T)method.Invoke(null, new object[] { fileName });
            }

            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Dictionary<,>))
            {
                var args = type.GetGenericArguments();
                var method = typeof(JsonSaveUtils).GetMethod(nameof(LoadDictionary)).MakeGenericMethod(args[0], args[1]);
                return (T)method.Invoke(null, new object[] { fileName });
            }

            string path = GetPath(fileName);
            if (!File.Exists(path)) return new T();

            string json = File.ReadAllText(path);
            return JsonUtility.FromJson<T>(json);
        }

        /// <summary>
        /// 同期のListの保存処理
        /// </summary>
        public static void SaveList<T>(string fileName, List<T> list)
        {
            var wrapper = new ListWrapper<T>() { list = list };
            File.WriteAllText(GetPath(fileName), JsonUtility.ToJson(wrapper, true));
        }

        /// <summary>
        /// 同期のListのLoad処理
        /// </summary>
        public static List<T> LoadList<T>(string fileName)
        {
            string path = GetPath(fileName);
            if (!File.Exists(path)) return new List<T>();
            string json = File.ReadAllText(path);
            var wrapper = JsonUtility.FromJson<ListWrapper<T>>(json);
            return wrapper.list ?? new List<T>();
        }

        /// <summary>
        /// 同期のDictionaryの保存処理
        /// </summary>
        public static void SaveDictionary<TKey, TValue>(string fileName, Dictionary<TKey, TValue> dict)
        {
            var wrapper = new DictionaryWrapper<TKey, TValue>();
            wrapper.FromDictionary(dict);
            File.WriteAllText(GetPath(fileName), JsonUtility.ToJson(wrapper, true));
        }

        /// <summary>
        /// 同期のDictionaryのLoad処理
        /// </summary>
        public static Dictionary<TKey, TValue> LoadDictionary<TKey, TValue>(string fileName)
        {
            string path = GetPath(fileName);
            if (!File.Exists(path)) return new Dictionary<TKey, TValue>();
            string json = File.ReadAllText(path);
            var wrapper = JsonUtility.FromJson<DictionaryWrapper<TKey, TValue>>(json);
            return wrapper.ToDictionary();
        }

        /// <summary>
        /// 非同期の保存処理
        /// </summary>
        public static async Task SaveAsync<T>(string fileName, T data)
        {
            var type = typeof(T);

            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>))
            {
                var elemType = type.GetGenericArguments()[0];
                var method = typeof(JsonSaveUtils).GetMethod(nameof(SaveListAsync)).MakeGenericMethod(elemType);
                await (Task)method.Invoke(null, new object[] { fileName, data });
                return;
            }

            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Dictionary<,>))
            {
                var args = type.GetGenericArguments();
                var method = typeof(JsonSaveUtils).GetMethod(nameof(SaveDictionaryAsync)).MakeGenericMethod(args[0], args[1]);
                await (Task)method.Invoke(null, new object[] { fileName, data });
                return;
            }

            string json = JsonUtility.ToJson(data, true);
            await File.WriteAllTextAsync(GetPath(fileName), json);
        }

        /// <summary>
        /// 非同期のLoad処理
        /// </summary>
        public static async Task<T> LoadAsync<T>(string fileName) where T : new()
        {
            var type = typeof(T);

            // List<T> の処理
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>))
            {
                var elemType = type.GetGenericArguments()[0];
                var method = typeof(JsonSaveUtils).GetMethod(nameof(LoadListAsync)).MakeGenericMethod(elemType);
                
                var task = (Task)method.Invoke(null, new object[] { fileName });
                await task;
                // dynamic を使わずリフレクションで Result を取得
                return (T)task.GetType().GetProperty("Result").GetValue(task);
            }

            // Dictionary<TKey, TValue> の処理
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Dictionary<,>))
            {
                var args = type.GetGenericArguments();
                var method = typeof(JsonSaveUtils).GetMethod(nameof(LoadDictionaryAsync)).MakeGenericMethod(args[0], args[1]);
                
                var task = (Task)method.Invoke(null, new object[] { fileName });
                await task;
                // dynamic を使わずリフレクションで Result を取得
                return (T)task.GetType().GetProperty("Result").GetValue(task);
            }

            string path = GetPath(fileName);
            if (!File.Exists(path)) return new T();

            string json = await File.ReadAllTextAsync(path);
            return JsonUtility.FromJson<T>(json);
        }

        /// <summary>
        /// 非同期のListの保存処理
        /// </summary>
        public static async Task SaveListAsync<T>(string fileName, List<T> list)
        {
            var wrapper = new ListWrapper<T>() { list = list };
            await File.WriteAllTextAsync(GetPath(fileName), JsonUtility.ToJson(wrapper, true));
        }

        /// <summary>
        /// 非同期のListのLoad処理
        /// </summary>
        public static async Task<List<T>> LoadListAsync<T>(string fileName)
        {
            string path = GetPath(fileName);
            if (!File.Exists(path)) return new List<T>();
            string json = await File.ReadAllTextAsync(path);
            var wrapper = JsonUtility.FromJson<ListWrapper<T>>(json);
            return wrapper.list ?? new List<T>();
        }

        /// <summary>
        /// 非同期のDictionaryの保存処理
        /// </summary>
        public static async Task SaveDictionaryAsync<TKey, TValue>(string fileName, Dictionary<TKey, TValue> dict)
        {
            var wrapper = new DictionaryWrapper<TKey, TValue>();
            wrapper.FromDictionary(dict);
            await File.WriteAllTextAsync(GetPath(fileName), JsonUtility.ToJson(wrapper, true));
        }

        /// <summary>
        /// 非同期のDictionaryのLoad処理
        /// </summary>
        public static async Task<Dictionary<TKey, TValue>> LoadDictionaryAsync<TKey, TValue>(string fileName)
        {
            string path = GetPath(fileName);
            if (!File.Exists(path)) return new Dictionary<TKey, TValue>();
            string json = await File.ReadAllTextAsync(path);
            var wrapper = JsonUtility.FromJson<DictionaryWrapper<TKey, TValue>>(json);
            return wrapper.ToDictionary();
        }
    }
}