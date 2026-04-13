using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntityStats : MonoBehaviour
{

    // можно сделать отдельно под тип врагов, и поставить рандомайзер на хп и монеты
    [Header("HP")]
    [SerializeField] float Health = 100;
    [SerializeField] float maxHealth = 100;
    [Header("Stamina")]
    [SerializeField] float stamina = 50;
    [SerializeField] float maxStamina = 50;
    [Header("Other")]
    [SerializeField] int money = 0;
}
