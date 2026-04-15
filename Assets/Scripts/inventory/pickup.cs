// Pickup.cs
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Pickup : MonoBehaviour {
    public Item itemData;            // заполняете в инспекторе (id, name, icon, amount…)

    void OnTriggerEnter2D(Collider2D other) {
        if (!other.CompareTag("Player"))
            return;

        bool added = Inventory.Instance.AddItem(itemData);
        if (added) {
            // Можно добавить визуальный эффект / звук
            Destroy(gameObject); // предмет исчезает
        }
        else {
            // Инвентарь полон – можно показать сообщение
            Debug.Log("Inventory full!");
        }
    }
}

