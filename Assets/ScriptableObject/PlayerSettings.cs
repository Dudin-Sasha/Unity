using System;
using UnityEngine;

[Serializable]
public class Controle
{   
    public KeyCode sneakKey = KeyCode.LeftControl;
    public KeyCode runKey = KeyCode.LeftShift;
    public KeyCode enteractKey = KeyCode.E;
    public KeyCode menuKey = KeyCode.Escape;
}

[Serializable]
public class Difficulty
{
    public string diffName;
    public float KSell = 1;
    public float Kbuy = 1;
    public float timeScale = 1;
}

[CreateAssetMenu(menuName = "ScrObj/PlayerSettings")]
public class PlayerSettings : ScriptableObject
{
    public Controle controle;
    public Difficulty[] difficulty;
}