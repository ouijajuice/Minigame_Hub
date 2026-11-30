using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text countText;

    public void Setup(IngredientData data, int count)
    {
        iconImage.sprite = data.icon;
        countText.text = count.ToString();
    }
}