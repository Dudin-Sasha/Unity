using System.Collections.Generic;
using System.ComponentModel;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class saveManager : MonoBehaviour {
    [SerializeField] private Save Save;
    [SerializeField] private Inventory inventory;
    [SerializeField] private GameObject Player;
    float time = 0;
    [SerializeField] private SaveObj SObj;
    [SerializeField] private PlayerSettings sett;
    [SerializeField] private InventoryUI inventoryUI;
    private SaveData data;




    //public string version = "1.0";
    //public float currentTime = 0f;
    //public Vector2 currentPosition = new Vector2(1f, 1f);
    //public string currentScene = "HomeScene";
    //public List<Item> items = new List<Item>();

    //public int currentHp = 0;
    //public int currentStamina = 0;
    //public int currentMoney = 0;
    //public string name = "traveller";

    private void Start() {
        inventoryUI.RefreshUI();
        Debug.Log("awake");
        Save = GetComponent<Save>();
        time += Time.deltaTime;

        //Save.UpdateData(SObj.saveNumber);
        //Save.SaveInfo(SObj.saveNumber);

        data = Save.UpdateData(SObj.saveNumber);


        Load(SObj.saveNumber);
        
        InvokeRepeating(nameof(save), 30f, 180f);
    }


    public void save() {
        var pos = Player.transform.position;
        time += Time.deltaTime;
        var i = inventory.items;
        string scene = SceneManager.GetActiveScene().name;
        Save.SaveGame(SObj.saveNumber, i, pos, scene, "1.0", time);
        Debug.Log($"saved with:\n   Player position {pos} on field {scene}\n    Played time {time}");
    }
    public void Load(int id) {
        Debug.Log("loadStarted");
        Debug.Log($"{data.currentPosition}, {data.items}, {data.currentTime}");

        Player.transform.position = data.currentPosition;
        inventory.items = data.items;
        time = data.currentTime;

    }

    private void Update() {
        if (Input.GetKeyDown(sett.controle.fastLoadKey) || Input.GetKeyDown(sett.controle.fastSaveKey)) {
            Debug.LogWarning("Прошло");
        }

        if (Input.GetKeyDown(sett.controle.fastLoadKey)) {
            Debug.Log("info is loaded");
            SceneManager.LoadScene(data.currentScene);
            //Load(SObj.saveNumber);
        }
        else if (Input.GetKeyDown(sett.controle.fastSaveKey)) {
            save();
        }
    }

    private void OnApplicationQuit() {
        save();
        SObj.saveNumber = -1;
    }


}
