using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Scene : MonoBehaviour
{
    public PlayerSettings settings;
    public PlayerMove PM;
    public GameObject escMenu;
    public GameObject Inventory;
    public GameObject map;
    //private bool check = false;

    
    void Start()
    {
        //PM = GameObject.FindWithTag("player").GetComponent<PlayerMove>();
        escMenu = GameObject.Find("EscMenu");
        Inventory = GameObject.Find("Inv");
        map = GameObject.Find("map");

        map.SetActive(false);
        escMenu.SetActive(false);
    }
    public void ToScene(string name) {
        Debug.Log("смена сцены на "+ name);
        SceneManager.LoadScene(name);
    }

    public void MoveTo(string location) {
        map.SetActive(false);
        switch (location){
            case "forest": {
                Debug.Log("move to forest");
                PM.MoveAt(38.25f, 8.26f);
                break;
            }
            case "spawn": {
                Debug.Log("move to spawn");
                PM.MoveAt(0f, 0f);
                break;
            }
        }
    }

    public void QuitGame() {
        Debug.Log("Выход из игры..."); 
        Application.Quit();
    }

    public void Esc()
    {
        bool check = !escMenu.activeSelf;
        bool mapFlag = map.activeSelf;

        escMenu.SetActive(check);
        if (check)
        {
            map.SetActive(false);
            Inventory.SetActive(false);
            Time.timeScale = 0;
        }
        else
        {
            map.SetActive(mapFlag);
            Inventory.SetActive(true);
            Time.timeScale = 1;
        }
    }

    public void Map() {
        if (!escMenu.activeSelf) {
            map.SetActive(!map.activeSelf);
            Inventory.SetActive(!Inventory.activeSelf);
        }
    }

    private void Update() {
        if (Input.GetKeyDown(settings.controle.mapKey)) {
            Map();
        }
        else if (Input.GetKeyDown(settings.controle.menuKey)) {
            Esc();
        }
    }


}
