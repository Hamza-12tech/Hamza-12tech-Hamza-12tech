using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public GameObject gamePanel;
    
    void Start()
    {
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(true);
        }
        if (gamePanel != null)
        {
            gamePanel.SetActive(false);
        }
        
        Time.timeScale = 0f; // إيقاف اللعبة عند القائمة الرئيسية
    }
    
    public void StartGame()
    {
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(false);
        }
        if (gamePanel != null)
        {
            gamePanel.SetActive(true);
        }
        
        Time.timeScale = 1f; // تشغيل اللعبة
    }
    
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("تم الخروج من اللعبة");
    }
    
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
