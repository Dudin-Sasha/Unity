using UnityEngine;
using System.IO;
using System.Collections.Generic;
using System;
using System.Text;
using TMPro;
using UnityEngine.Rendering;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[System.Serializable]
public class SaveData
{
    public string version = "1.0";
    public float currentTime = 0f;
    public Vector2 currentPosition = new Vector2(1f,1f);
    public string currentScene = "HomeField";
    public List<Item> items = new List<Item>();

    public int currentHp = 0;
    public int currentStamina = 0;
    public int currentMoney = 0;
    public string name = "traveller";

}



public class Save : MonoBehaviour
{
    private readonly string version = "1.0";
    private SaveData data = new SaveData { };

    public TextMeshProUGUI[] slots;


    public static Save Instance;

    [SerializeField] private SaveObj SObj;



    private string GetSavePath(int slot){
        return Application.persistentDataPath + $"/save{slot}.json";
    }


    #region Base64
    private static string EncryptBase64(string plainText)
    {
        byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
        return Convert.ToBase64String(plainBytes);
        //return plainText; 
    }

    private static string DecryptBase64(string encryptedText)
    {
        byte[] encryptedBytes = Convert.FromBase64String(encryptedText);
        return Encoding.UTF8.GetString(encryptedBytes);
        //return encryptedText;
    }
    #endregion

    #region SaveLoad
    public void SaveGame(int slot, List<Item> items, Vector2 pos, string scene = "HomeField", string version = "1.0", float time = 0, int currentHp = 100,int currentMoney = 10,int currentStamina = 100)
    {
        data.currentTime = time;//тут бы что-то типа ввода какой у меня там бест тайм, но игры то самой нету...
        data.currentMoney = 0;
        data.currentStamina = 0;
        data.currentScene = scene;
        data.currentPosition = pos;
        data.currentHp = 0;
        data.version = "1.0";
        string json = JsonUtility.ToJson(data);
        File.WriteAllText(GetSavePath(slot), EncryptBase64(json));
        Debug.Log($"Игра сохранена в слот {slot}");
    }

    public void LoadGame(int slot)
    {
        //Debug.Log(slot);
        SObj.saveNumber = slot;
        string path = GetSavePath(slot);
        //Debug.Log(File.Exists(path));
        if (File.Exists(path))
        {
            string json = DecryptBase64(File.ReadAllText(GetSavePath(slot)));
            data = JsonUtility.FromJson<SaveData>(json);
            if (version != data.version) {
                //Debug.LogError($"не подходящая версия {data.version}, a надо {version}");
            }
            else{
                SaveInfo(slot);
                SceneManager.LoadScene(data.currentScene);
                //Debug.Log("SceneManager.LoadScene(data.currentScene);");
            }

        }
        else
        {
            SaveGame(slot, new List<Item>(),new Vector2(0,0),"HomeField", "1.0", 0, 100, 10, 100);
            LoadGame(slot);
        }
    }
    #endregion

    public SaveData UpdateData(int slot) {
        string json = DecryptBase64(File.ReadAllText(GetSavePath(slot)));
        return data = JsonUtility.FromJson<SaveData>(json);
    }

    public void SaveInfo(int slot)
    {
        try
        {
            string json = DecryptBase64(File.ReadAllText(GetSavePath(slot)));
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            string Text = $"Версия: {data.version}\n{data.currentPosition}\nТекущее игровое время: {data.currentTime} сек\nЛокация: {data.currentScene}";
            //Debug.Log(GetSavePath(slot));
            Debug.Log(Text);
            slots[slot].text = Text;
        }
        catch (System.Exception)
        {
            // Debug.Log(e.Message);
        }
    }

    void Start()
    {
        SaveInfo(0);
        SaveInfo(1);
    }

    //void FixedUpdate() {
    //    if (Input.GetKeyDown(KeyCode.F5)) {
    //        SaveGame();
    //        Debug.Log("Quick Save (F5)");
    //    }

    //    if (Input.GetKeyDown(KeyCode.F9)) {
    //        LoadGame();
    //        Debug.Log("Quick Load (F9)");
    //    }
    //}


}