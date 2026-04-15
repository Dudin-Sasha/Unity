using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Trigger : MonoBehaviour {
    public PlayerSettings sett;
    [SerializeField] bool isTriggered = false;
    [Tooltip("Клавиша, которая будет открывать/закрывать меню")]
    public KeyCode toggleKey = KeyCode.E;
    public GameObject player;
    private Scene scene;



    int c = 0;

    void Start() {
        toggleKey = sett.controle.enteractKey;
        StartCoroutine(ExecuteAfterTime(0.5f));
        player = GameObject.FindWithTag("Player");

    }
    IEnumerator ExecuteAfterTime(float delay) {
        while (true) {
            if (isTriggered & (Vector3.Distance(gameObject.transform.position, player.transform.position) > 3f)) {
                isTriggered = false;
            }
            yield return new WaitForSeconds(delay);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        isTriggered = true;
        Debug.Log(isTriggered);
    }

    public void Update() {
        if (Input.GetKeyDown(toggleKey)) {
            Debug.Log($"{toggleKey}\n{Input.GetKeyDown(toggleKey)} \n{c++}");
        }
        if (isTriggered && Input.GetKeyDown(toggleKey)) {
            string tag = gameObject.tag;
            Debug.Log(tag);
            //SceneManager.LoadScene(tag);


            switch (tag) {
                case "HomeField": {
                    Debug.Log("e");
                    SceneManager.LoadScene(tag);
                    break;
                }

                case "GamingField": {
                    Debug.Log("e");
                    SceneManager.LoadScene(tag);
                    break;
                }
                case "fastTravel": {
                    break;
                }
                //}
                //else if(gameObject.tag == "fastTravel") {
                //    //откроется карта с точками для тп, и большая часть должна быть залочена
                //}
            }

        }



    }
}
