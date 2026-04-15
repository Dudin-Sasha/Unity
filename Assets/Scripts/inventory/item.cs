// Item.cs – базовый класс предмета
using UnityEngine;

[System.Serializable]
public class Item {
    public string id;          // уникальный ключ, например "gold_coin"
    public string name;        // название, отображаемое в UI
    public Sprite icon;        // иконка для инвентаря
    public int amount = 1;     // стек (по умолчанию 1)
    public bool stackable = true;
}
