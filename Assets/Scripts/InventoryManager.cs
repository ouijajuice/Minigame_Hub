using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    [Header("Ingredient Database")]
    [SerializeField] private List<IngredientData> allIngredients = new List<IngredientData>();

    private Dictionary<string, IngredientData> _database = new Dictionary<string, IngredientData>();

    // Subscribe your UI to this event so it only updates when items change
    public event Action OnInventoryChanged;

    private Dictionary<string, int> _ingredients = new Dictionary<string, int>();
    private string _savePath;

    public IReadOnlyDictionary<string, int> GetAllIngredients() => _ingredients;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        _savePath = Path.Combine(Application.persistentDataPath, "inventory.json");

        foreach (var item in allIngredients)
        {
            if (item != null && !string.IsNullOrEmpty(item.id))
            {
                _database[item.id] = item;
            }
        }

        LoadInventory();
    }

    // for adding and removing ingredients by IngredientData
    public void AddIngredient(IngredientData data, int amount = 1) => AddIngredient(data.id, amount);
    public bool RemoveIngredient(IngredientData data, int amount = 1) => RemoveIngredient(data.id, amount);

    // for adding and removing ingredients by string id (id string is never capitalized)
    public void AddIngredient(string id, int amount = 1)
    {
        if (amount <= 0) return;

        if (_ingredients.ContainsKey(id))
            _ingredients[id] += amount;
        else
            _ingredients[id] = amount;

        SaveInventory();
        OnInventoryChanged?.Invoke();
    }

    public bool RemoveIngredient(string id, int amount = 1)
    {
        if (amount <= 0 || !HasEnough(id, amount)) return false;

        _ingredients[id] -= amount;
        if (_ingredients[id] <= 0)
            _ingredients.Remove(id);

        SaveInventory();
        OnInventoryChanged?.Invoke();
        return true;
    }

    public bool HasEnough(string id, int amount)
    {
        return _ingredients.TryGetValue(id, out int current) && current >= amount;
    }

    public int GetCount(string id)
    {
        return _ingredients.TryGetValue(id, out int current) ? current : 0;
    }

    // --- Persistence (JSON) ---

    public void SaveInventory()
    {
        InventorySaveData data = new InventorySaveData();
        foreach (var pair in _ingredients)
        {
            data.entries.Add(new IngredientEntry { id = pair.Key, count = pair.Value });
        }

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(_savePath, json);
    }

    public void LoadInventory()
    {
        _ingredients.Clear();
        if (!File.Exists(_savePath)) return;

        string json = File.ReadAllText(_savePath);
        InventorySaveData data = JsonUtility.FromJson<InventorySaveData>(json);

        if (data?.entries != null)
        {
            foreach (var entry in data.entries)
            {
                _ingredients[entry.id] = entry.count;
            }
        }
        OnInventoryChanged?.Invoke();
    }

    public IngredientData GetIngredientData(string id)
    {
        return _database.TryGetValue(id, out IngredientData data) ? data : null;
    }


    [Serializable]
    private class IngredientEntry
    {
        public string id;
        public int count;
    }

    [Serializable]
    private class InventorySaveData
    {
        public List<IngredientEntry> entries = new List<IngredientEntry>();
    }
}