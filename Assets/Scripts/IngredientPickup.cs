using UnityEngine;

[RequireComponent(typeof(Collider))]
public class IngredientPickup : MonoBehaviour
{
    [SerializeField] private IngredientData ingredient;
    [SerializeField] private int amount = 1;

    private bool _isCollected;

    private void OnTriggerEnter(Collider other)
    {
        if (_isCollected || !other.CompareTag("Player")) return;

        if (ingredient != null && InventoryManager.Instance != null)
        {
            _isCollected = true;
            InventoryManager.Instance.AddIngredient(ingredient, amount);
            Destroy(gameObject);
        }
    }
}