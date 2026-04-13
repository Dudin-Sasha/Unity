using System;
using UnityEngine;

[Serializable]
public class DialogLine
{
    public string speaker;    
    public string text;             
    public string[] answers;        
    public int[] nextLineIds = {-1};       // id следующей реплики для каждого варианта (-1 = конец)
}

[CreateAssetMenu(menuName = "ScrObj/Dialog/DialogAsset")]
public class DialogAsset : ScriptableObject
{
    public DialogLine[] lines;
}