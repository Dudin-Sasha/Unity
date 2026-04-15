// InventoryUI.cs
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class InventoryUI : MonoBehaviour
{
    public GameObject slotPrefab;          // префаб ячейки
    public Transform slotsParent;          // объект Grid Layout Group
    private List<InventorySlot> slots = new List<InventorySlot>();

    void Start()
    {
        // Создаём пустые слоты согласно capacity
        for (int i = 0; i < Inventory.Instance.capacity; i++)
        {
            GameObject go = Instantiate(slotPrefab, slotsParent);
            slots.Add(go.GetComponent<InventorySlot>());
        }

        RefreshUI();
    }

    //void OnEnable()  { Inventory.Instance.OnChanged.AddListener(RefreshUI); }
    //void OnDisable() { Inventory.Instance.OnChanged.RemoveListener(RefreshUI); }

    public void RefreshUI()
    {
        // Очистка
        foreach (var s in slots) s.SetItem(null);

        // Заполнение текущими предметами
        for (int i = 0; i < Inventory.Instance.items.Count; i++)
        {
            slots[i].SetItem(Inventory.Instance.items[i]);
        }
    }
}
