using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameController : MonoBehaviour
{
    public GameObject blockPrefab;
    public Transform spawnPoint;
    public TextMeshProUGUI scoreText;
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;
    
    private Block currentBlock;
    private Block previousBlock;
    private int score = 0;
    private bool isGameOver = false;
    private float blockHeight = 1f;
    private Color[] blockColors;
    private int colorIndex = 0;
    
    void Start()
    {
        blockColors = new Color[]
        {
            new Color(1f, 0.5f, 0.5f), // أحمر فاتح
            new Color(0.5f, 1f, 0.5f), // أخضر فاتح
            new Color(0.5f, 0.5f, 1f), // أزرق فاتح
            new Color(1f, 1f, 0.5f), // أصفر فاتح
            new Color(1f, 0.5f, 1f), // بنفسجي فاتح
            new Color(0.5f, 1f, 1f)  // سماوي فاتح
        };
        
        SpawnFirstBlock();
        UpdateScore();
    }
    
    void Update()
    {
        if (isGameOver) return;
        
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            PlaceBlock();
        }
    }
    
    void SpawnFirstBlock()
    {
        GameObject blockObj = Instantiate(blockPrefab, spawnPoint.position, Quaternion.identity);
        currentBlock = blockObj.GetComponent<Block>();
        currentBlock.StopMoving();
        previousBlock = currentBlock;
    }
    
    void PlaceBlock()
    {
        if (currentBlock == null || !currentBlock.isMoving) return;
        
        currentBlock.StopMoving();
        
        // حساب التداخل
        float overlapX = CalculateOverlap(currentBlock.transform, previousBlock.transform, Vector3.right);
        float overlapZ = CalculateOverlap(currentBlock.transform, previousBlock.transform, Vector3.forward);
        
        if (overlapX <= 0 || overlapZ <= 0)
        {
            GameOver();
            return;
        }
        
        // قطع الجزء الزائد
        currentBlock.CutBlock(overlapX, overlapZ);
        
        // زيادة النقاط
        score++;
        UpdateScore();
        
        // إنشاء الكتلة التالية
        SpawnNextBlock();
    }
    
    float CalculateOverlap(Transform current, Transform previous, Vector3 axis)
    {
        float currentMin = current.position.x - current.localScale.x / 2f;
        float currentMax = current.position.x + current.localScale.x / 2f;
        float previousMin = previous.position.x - previous.localScale.x / 2f;
        float previousMax = previous.position.x + previous.localScale.x / 2f;
        
        if (axis == Vector3.forward)
        {
            currentMin = current.position.z - current.localScale.z / 2f;
            currentMax = current.position.z + current.localScale.z / 2f;
            previousMin = previous.position.z - previous.localScale.z / 2f;
            previousMax = previous.position.z + previous.localScale.z / 2f;
        }
        
        float overlapStart = Mathf.Max(currentMin, previousMin);
        float overlapEnd = Mathf.Min(currentMax, previousMax);
        
        return overlapEnd - overlapStart;
    }
    
    void SpawnNextBlock()
    {
        Vector3 spawnPos = spawnPoint.position + Vector3.up * blockHeight * (score + 1);
        GameObject blockObj = Instantiate(blockPrefab, spawnPos, Quaternion.identity);
        currentBlock = blockObj.GetComponent<Block>();
        currentBlock.SetPreviousBlock(previousBlock);
        
        // تغيير اللون
        colorIndex = (colorIndex + 1) % blockColors.Length;
        Renderer renderer = blockObj.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = blockColors[colorIndex];
        }
        
        previousBlock = currentBlock;
    }
    
    void UpdateScore()
    {
        if (scoreText != null)
        {
            scoreText.text = "النقاط: " + score.ToString();
        }
    }
    
    public void GameOver()
    {
        isGameOver = true;
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        if (finalScoreText != null)
        {
            finalScoreText.text = "النقاط النهائية: " + score.ToString();
        }
    }
    
    public void RestartGame()
    {
        // إعادة تشغيل اللعبة
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
}
