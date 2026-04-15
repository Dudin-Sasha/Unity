using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Inventory : MonoBehaviour {
    public static Inventory Instance;        
    public int capacity = 7;                 
    public List<Item> items = new List<Item>();

    public UnityEvent OnChanged = new UnityEvent();

    void Awake() {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else
            Destroy(gameObject);
    }

    // Добавить предмет, учитывая складывание
    public bool AddItem(Item newItem) {
        if (newItem.stackable) {
            // ищем уже существующий стек
            Item existing = items.Find(i => i.id == newItem.id);
            if (existing != null) {
                existing.amount += newItem.amount;
                OnChanged.Invoke();
                return true;
            }
        }

        // если место свободно – добавляем новую ячейку
        if (items.Count < capacity) {
            items.Add(newItem);
            OnChanged.Invoke();
            return true;
        }
        return false; // инвентарь полон
    }

    // Удалить (например, после использования)
    public void RemoveItem(string id, int count = 1) {
        Item it = items.Find(i => i.id == id);
        it.amount -= count;
        if (it.amount <= 0) {
            items.Remove(it);
            OnChanged.Invoke();
        }
    }
}
