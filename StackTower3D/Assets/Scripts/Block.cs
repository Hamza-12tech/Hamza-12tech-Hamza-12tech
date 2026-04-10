using UnityEngine;

public class Block : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Vector3 moveDirection = Vector3.right;
    public bool isMoving = true;
    
    private Vector3 originalScale;
    private Block previousBlock;
    private GameController gameController;
    
    void Start()
    {
        originalScale = transform.localScale;
        gameController = FindObjectOfType<GameController>();
    }
    
    void Update()
    {
        if (isMoving)
        {
            transform.position += moveDirection * moveSpeed * Time.deltaTime;
            
            // حدود الحركة (تتحرك ذهاباً وإياباً)
            float limit = 3f;
            if (transform.position.x > limit || transform.position.x < -limit)
            {
                moveDirection = -moveDirection;
            }
        }
    }
    
    public void SetPreviousBlock(Block prevBlock)
    {
        previousBlock = prevBlock;
    }
    
    public void StopMoving()
    {
        isMoving = false;
    }
    
    public void CutBlock(float overlapX, float overlapZ)
    {
        // حساب الجزء الزائد وقطعه
        Vector3 currentScale = transform.localScale;
        
        float newScaleX = Mathf.Abs(overlapX);
        float newScaleZ = Mathf.Abs(overlapZ);
        
        if (newScaleX <= 0.1f || newScaleZ <= 0.1f)
        {
            gameController.GameOver();
            return;
        }
        
        // تعديل حجم الكتلة
        transform.localScale = new Vector3(newScaleX, currentScale.y, newScaleZ);
        
        // إزاحة الكتلة لتتوسط الجزء المتبقي
        Vector3 currentPosition = transform.position;
        float offsetX = (currentScale.x - newScaleX) / 2f * Mathf.Sign(moveDirection.x);
        transform.position = new Vector3(currentPosition.x - offsetX, currentPosition.y, currentPosition.z);
    }
}
