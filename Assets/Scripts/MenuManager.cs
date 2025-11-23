using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    public void Salir()
    {
        Application.Quit();
    }
    public void Jugar()
    {
        SceneManager.LoadScene("Nivel");
    }
    public void Creditos()
    {
        SceneManager.LoadScene("Creditos");
    }
    public void Menu()
    {
        SceneManager.LoadScene("Menu");
    }
}
