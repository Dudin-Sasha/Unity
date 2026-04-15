using System;
using UnityEngine;

[Serializable]
public class Controle
{   
    public KeyCode sneakKey = KeyCode.LeftControl;
    public KeyCode runKey = KeyCode.LeftShift;
    public KeyCode enteractKey = KeyCode.E;
    public KeyCode menuKey = KeyCode.Escape;
    public KeyCode mapKey = KeyCode.M;
    public KeyCode fastSaveKey = KeyCode.F5;
    public KeyCode fastLoadKey = KeyCode.F9;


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