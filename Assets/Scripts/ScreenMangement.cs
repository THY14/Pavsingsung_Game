using UnityEngine;
using UnityEngine.SceneManagement; 

public class MyLevelLoader : MonoBehaviour
{
    public void LoadGame()
    {
        SceneManager.LoadScene("Game_sence");
    }
    public void LoadMenu()
    {
        SceneManager.LoadScene("Start_sence");
    }
    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}