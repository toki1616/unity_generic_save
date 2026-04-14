using System.Collections.Generic;
using UnityEngine;
using My.Save;
using System.Threading.Tasks;

public class JsonSaveTest : MonoBehaviour
{
    private async void Start()
    {
        Debug.Log("=== JsonSaveUtils Test Start ===");

        TestNormalClass();
        TestList();
        TestDictionary();

        await TestAsyncAll();

        Debug.Log("=== JsonSaveUtils Test End ===");
    }

    void TestNormalClass()
    {
        var data = new PlayerData() { name = "Alice", level = 5, hp = 123.4f };
        JsonSaveUtils.Save("PlayerData", data);
        var loaded = JsonSaveUtils.Load<PlayerData>("PlayerData");
        Debug.Log($"[Normal] name={loaded.name}, level={loaded.level}, hp={loaded.hp}");
    }

    void TestList()
    {
        var list = new List<int>() { 10, 20, 30 };
        JsonSaveUtils.Save("IntList", list);
        var loaded = JsonSaveUtils.Load<List<int>>("IntList");
        Debug.Log("[List] " + string.Join(", ", loaded));
    }

    void TestDictionary()
    {
        var dict = new Dictionary<string, int>() { { "apple", 100 }, { "banana", 200 } };
        JsonSaveUtils.Save("FruitDict", dict);
        var loaded = JsonSaveUtils.Load<Dictionary<string, int>>("FruitDict");
        foreach (var kv in loaded)
            Debug.Log($"[Dict] {kv.Key} = {kv.Value}");
    }

    async Task TestAsyncAll()
    {
        Debug.Log("--- Async Tests Starting ---");

        await TestNormalClassAsync();
        await TestListAsync();
        await TestDictionaryAsync();
    }

    async Task TestNormalClassAsync()
    {
        var data = new PlayerData() { name = "Bob (Async)", level = 99, hp = 999.9f };
        
        await JsonSaveUtils.SaveAsync("PlayerDataAsync", data);
        var loaded = await JsonSaveUtils.LoadAsync<PlayerData>("PlayerDataAsync");
        
        Debug.Log($"[Async Normal] name={loaded.name}, level={loaded.level}, hp={loaded.hp}");
    }

    async Task TestListAsync()
    {
        var asyncList = new List<string>() { "Async_A", "Async_B", "Async_C" };
        
        await JsonSaveUtils.SaveAsync("AsyncList", asyncList);
        var loaded = await JsonSaveUtils.LoadAsync<List<string>>("AsyncList");
        
        Debug.Log("[Async List] " + string.Join(", ", loaded));
    }

    async Task TestDictionaryAsync()
    {
        var asyncDict = new Dictionary<int, string>() { { 1, "Gold" }, { 2, "Silver" } };
        
        await JsonSaveUtils.SaveAsync("AsyncDict", asyncDict);
        var loaded = await JsonSaveUtils.LoadAsync<Dictionary<int, string>>("AsyncDict");
        
        foreach (var kv in loaded)
            Debug.Log($"[Async Dict] {kv.Key} = {kv.Value}");
    }
}

[System.Serializable]
public class PlayerData
{
    public string name;
    public int level;
    public float hp;
}