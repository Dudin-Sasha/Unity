using UnityEngine;
using UnityEngine.SceneManagement;

public class Scene : MonoBehaviour
{
    public GameObject escMenu;
    private bool check = false;

    
    void Start()
    {
        // escMenu = GameObject.Find("EscMenu");
    }
    public void ToScene(string name) {
        Debug.Log("смена сцены на "+ name);
        SceneManager.LoadScene(name);
    }

    public void QuitGame() {
        Debug.Log("Выход из игры..."); 
        Application.Quit();
    }

    public void Esc()
    {
        check = !check;
        escMenu.SetActive(check);
        if (check)
        {
            Time.timeScale = 0;
        }
        else
        {
            Time.timeScale = 1;
        }
    }

}
