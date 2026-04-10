using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public GameObject startPanel;
    public GameObject gameOverPanel;
    public Text scoreText;
    public Text finalScoreText;
    
    void Start()
    {
        if (startPanel != null)
        {
            startPanel.SetActive(true);
        }
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }
    
    public void ShowStartPanel()
    {
        if (startPanel != null)
        {
            startPanel.SetActive(true);
        }
    }
    
    public void HideStartPanel()
    {
        if (startPanel != null)
        {
            startPanel.SetActive(false);
        }
    }
    
    public void ShowGameOverPanel(int score)
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        if (finalScoreText != null)
        {
            finalScoreText.text = "النقاط النهائية: " + score.ToString();
        }
    }
    
    public void UpdateScoreText(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = "النقاط: " + score.ToString();
        }
    }
}
