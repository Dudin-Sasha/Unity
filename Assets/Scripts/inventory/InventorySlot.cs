// InventorySlot.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventorySlot : MonoBehaviour {
    public Image iconImage;
    public TextMeshProUGUI amountText;

    public void SetItem(Item item) {
        if (item == null) {
            iconImage.enabled = false;
            amountText.gameObject.SetActive(false);
            return;
        }

        iconImage.sprite = item.icon;
        iconImage.enabled = true;

        amountText.gameObject.SetActive(item.stackable && item.amount > 1);
        amountText.text = item.amount.ToString();
    }
}
