using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    // Game start karne ke liye
    public void StartGame()
    {
        SceneManager.LoadScene("Level 1");
    }


    public void ExitGame()
    {
        
        Application.Quit(); 
    }
}