using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
    public void PlayGame()
    {
        GameManager.lives = 3;
        GameManager.score = 0;
        GameManager.collectedItems.Clear();
        SceneManager.LoadScene("Historia");
    }
     public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Saiu do jogo");
    }
}
