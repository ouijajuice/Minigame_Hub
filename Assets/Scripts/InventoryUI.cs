using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private Transform slotContainer;
    [SerializeField] private InventorySlotUI slotPrefab;

    private void Start()
    {
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.OnInventoryChanged += RefreshUI;
            RefreshUI();
        }
        else
        {
            Debug.LogError("InventoryUI: No InventoryManager found in the scene!");
        }
    }

    private void OnDestroy()
    {
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.OnInventoryChanged -= RefreshUI;
        }
    }

    public void RefreshUI()
    {
        foreach (Transform child in slotContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (var pair in InventoryManager.Instance.GetAllIngredients())
        {
            IngredientData data = InventoryManager.Instance.GetIngredientData(pair.Key);
            if (data == null)
            {
                Debug.LogWarning($"InventoryUI: Could not find IngredientData for ID '{pair.Key}'. Check InventoryManager's All Ingredients list.");
                continue;
            }

            InventorySlotUI slot = Instantiate(slotPrefab, slotContainer);
            slot.Setup(data, pair.Value);
        }
    }
}