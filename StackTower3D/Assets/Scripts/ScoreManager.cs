using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }
    
    private int score = 0;
    private int highScore = 0;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        // تحميل أعلى نقاط من PlayerPrefs
        highScore = PlayerPrefs.GetInt("HighScore", 0);
    }
    
    public void AddScore(int points = 1)
    {
        score += points;
        
        // تحديث أعلى نقاط إذا لزم الأمر
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }
    }
    
    public void ResetScore()
    {
        score = 0;
    }
    
    public int GetScore()
    {
        return score;
    }
    
    public int GetHighScore()
    {
        return highScore;
    }
}
