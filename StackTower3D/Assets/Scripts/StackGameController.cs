using UnityEngine;
using UnityEngine.SceneManagement;

public class StackGameController : MonoBehaviour
{
    [Header("إعدادات اللعبة")]
    public GameObject blockPrefab;
    public Transform spawnPoint;
    public float blockHeight = 1f;
    public float initialBlockSize = 2f;
    
    [Header("UI")]
    public UnityEngine.UI.Text scoreText;
    public UnityEngine.UI.Text highScoreText;
    public GameObject gameOverPanel;
    public UnityEngine.UI.Text finalScoreText;
    
    [Header("الإعدادات الأخرى")]
    public Camera gameCamera;
    
    private Block currentBlock;
    private Block previousBlock;
    private int score = 0;
    private bool isGameOver = false;
    private Color[] blockColors;
    private int colorIndex = 0;
    private Vector3 currentBlockSize;
    
    void Start()
    {
        // تعريف الألوان
        blockColors = new Color[]
        {
            new Color(1f, 0.5f, 0.5f),
            new Color(0.5f, 1f, 0.5f),
            new Color(0.5f, 0.5f, 1f),
            new Color(1f, 1f, 0.5f),
            new Color(1f, 0.5f, 1f),
            new Color(0.5f, 1f, 1f),
            new Color(1f, 0.75f, 0.5f),
            new Color(0.75f, 0.5f, 1f)
        };
        
        currentBlockSize = new Vector3(initialBlockSize, blockHeight, initialBlockSize);
        
        // إنشاء الكتلة الأولى
        SpawnFirstBlock();
        
        // تحديث UI
        UpdateUI();
        
        // إخفاء لوحة Game Over
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }
    
    void Update()
    {
        if (isGameOver) return;
        
        // التحقق من الإدخال
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.touchCount > 0)
        {
            PlaceBlock();
        }
    }
    
    void SpawnFirstBlock()
    {
        Vector3 spawnPos = spawnPoint.position;
        GameObject blockObj = Instantiate(blockPrefab, spawnPos, Quaternion.identity);
        
        blockObj.transform.localScale = currentBlockSize;
        
        currentBlock = blockObj.GetComponent<Block>();
        if (currentBlock != null)
        {
            currentBlock.StopMoving();
        }
        
        // تعيين اللون
        SetBlockColor(blockObj, 0);
        
        previousBlock = currentBlock;
    }
    
    void PlaceBlock()
    {
        if (currentBlock == null || !currentBlock.isMoving || isGameOver) return;
        
        // إيقاف حركة الكتلة الحالية
        currentBlock.StopMoving();
        
        // حساب التداخل مع الكتلة السابقة
        float overlapX = CalculateOverlap(
            currentBlock.transform.position.x, currentBlock.transform.localScale.x,
            previousBlock.transform.position.x, previousBlock.transform.localScale.x
        );
        
        float overlapZ = CalculateOverlap(
            currentBlock.transform.position.z, currentBlock.transform.localScale.z,
            previousBlock.transform.position.z, previousBlock.transform.localScale.z
        );
        
        // التحقق من فقدان اللعبة
        if (overlapX <= 0.1f || overlapZ <= 0.1f)
        {
            GameOver();
            return;
        }
        
        // قطع الجزء الزائد
        CutBlock(overlapX, overlapZ);
        
        // زيادة النقاط
        score++;
        
        // تحديث حجم الكتلة للكتلة التالية
        currentBlockSize = new Vector3(overlapX, blockHeight, overlapZ);
        
        // تحديث UI
        UpdateUI();
        
        // إنشاء الكتلة التالية
        SpawnNextBlock();
    }
    
    float CalculateOverlap(float pos1, float size1, float pos2, float size2)
    {
        float min1 = pos1 - size1 / 2f;
        float max1 = pos1 + size1 / 2f;
        float min2 = pos2 - size2 / 2f;
        float max2 = pos2 + size2 / 2f;
        
        float overlapStart = Mathf.Max(min1, min2);
        float overlapEnd = Mathf.Min(max1, max2);
        
        return overlapEnd - overlapStart;
    }
    
    void CutBlock(float overlapX, float overlapZ)
    {
        // تعديل حجم الكتلة الحالية
        currentBlock.transform.localScale = new Vector3(overlapX, blockHeight, overlapZ);
        
        // إزاحة الكتلة لتتوسط الجزء المتبقي
        Vector3 currentPos = currentBlock.transform.position;
        Vector3 prevPos = previousBlock.transform.position;
        
        float offsetX = 0f;
        float offsetZ = 0f;
        
        if (currentPos.x > prevPos.x)
        {
            offsetX = -(currentBlock.transform.localScale.x - overlapX) / 2f;
        }
        else if (currentPos.x < prevPos.x)
        {
            offsetX = (currentBlock.transform.localScale.x - overlapX) / 2f;
        }
        
        if (currentPos.z > prevPos.z)
        {
            offsetZ = -(currentBlock.transform.localScale.z - overlapZ) / 2f;
        }
        else if (currentPos.z < prevPos.z)
        {
            offsetZ = (currentBlock.transform.localScale.z - overlapZ) / 2f;
        }
        
        currentBlock.transform.position = new Vector3(
            currentPos.x + offsetX,
            currentPos.y,
            currentPos.z + offsetZ
        );
    }
    
    void SpawnNextBlock()
    {
        // حساب موضعspawn للكتلة الجديدة
        Vector3 spawnPos = spawnPoint.position + Vector3.up * (blockHeight * (score + 1));
        
        GameObject blockObj = Instantiate(blockPrefab, spawnPos, Quaternion.identity);
        blockObj.transform.localScale = currentBlockSize;
        
        currentBlock = blockObj.GetComponent<Block>();
        if (currentBlock != null)
        {
            currentBlock.SetPreviousBlock(previousBlock);
            
            // زيادة السرعة قليلاً مع كل كتلة
            currentBlock.moveSpeed = 3f + (score * 0.3f);
        }
        
        // تعيين لون جديد
        colorIndex = (colorIndex + 1) % blockColors.Length;
        SetBlockColor(blockObj, colorIndex);
        
        previousBlock = currentBlock;
    }
    
    void SetBlockColor(GameObject block, int colorIdx)
    {
        Renderer renderer = block.GetComponent<Renderer>();
        if (renderer != null && colorIdx < blockColors.Length)
        {
            renderer.material.color = blockColors[colorIdx];
        }
    }
    
    void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "النقاط: " + score.ToString();
        }
        
        if (highScoreText != null)
        {
            int highScore = PlayerPrefs.GetInt("HighScore", 0);
            highScoreText.text = "أفضل نتيجة: " + highScore.ToString();
        }
    }
    
    void GameOver()
    {
        isGameOver = true;
        
        // حفظ أعلى نقاط
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (score > highScore)
        {
            PlayerPrefs.SetInt("HighScore", score);
            PlayerPrefs.Save();
        }
        
        // إظهار لوحة Game Over
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        
        if (finalScoreText != null)
        {
            finalScoreText.text = "النقاط النهائية: " + score.ToString();
        }
        
        // إسقاط الكتل المتبقية
        DropRemainingBlocks();
    }
    
    void DropRemainingBlocks()
    {
        if (currentBlock != null)
        {
            Rigidbody rb = currentBlock.gameObject.AddComponent<Rigidbody>();
            if (rb != null)
            {
                rb.useGravity = true;
            }
        }
    }
    
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
