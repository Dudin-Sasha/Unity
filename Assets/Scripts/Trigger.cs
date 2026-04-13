using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Trigger : MonoBehaviour
{
    public PlayerSettings sett;
    [SerializeField] bool isTriggered = false;
    [Tooltip("Клавиша, которая будет открывать/закрывать меню")]
    public GameObject player;
    private Scene scene;
    public KeyCode toggleKey = KeyCode.E;

    


    void Start()
    {
        toggleKey = sett.controle.enteractKey;
        StartCoroutine(ExecuteAfterTime(1.0f)); 
        player = GameObject.FindWithTag("Player");
    }
    IEnumerator ExecuteAfterTime(float delay)
    {
        while (true)
        {
            // float distance = Vector3.Distance(gameObject.transform.position, player.transform.position);
            // Debug.Log(distance);
            // Debug.Log(isTriggered);   

            if(isTriggered & (Vector3.Distance(gameObject.transform.position, player.transform.position)>3f))
            {
                isTriggered = false;
            }
            yield return new WaitForSeconds(delay);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        isTriggered = true;
        Debug.Log(isTriggered);   

    }

    public void Update()
    {
        if (isTriggered && Input.GetKeyDown(toggleKey))
        {
            Debug.Log("e");
            Debug.Log(gameObject.tag);
            // Debug.Log(gameObject.tag=="HomeField");
            SceneManager.LoadScene(gameObject.tag);
            // scene.ToScene(gameObject.tag);
        }
    }



}
