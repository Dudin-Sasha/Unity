using UnityEngine;

public class MainBtn : MonoBehaviour
{
    [SerializeField] private GameObject loadMenu;
    public void Quit() {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void LoadMenu() {
        loadMenu.SetActive(!loadMenu.activeSelf);
    }

}
