using UnityEngine;

[CreateAssetMenu(fileName = "NewIngredient", menuName = "Inventory/Ingredient Data")]
public class IngredientData : ScriptableObject
{
    [Header("Core Info")]
    public string id;           // Unique key used for saving (e.g., "garlic")
    public string displayName;  // Shown in UI (e.g., "Fresh Garlic")
    [TextArea] public string description;

    [Header("Visuals")]
    public Sprite icon;         // For UI slots
    public GameObject prefab;   // 3D model / world pickup

    // Add more fields anytime without breaking existing save files:
    // public int sellPrice;
    // public AudioClip pickupSound;
}