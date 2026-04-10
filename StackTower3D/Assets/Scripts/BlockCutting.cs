using UnityEngine;

public class BlockCutting : MonoBehaviour
{
    private Vector3 originalScale;
    private GameController gameController;
    
    void Start()
    {
        originalScale = transform.localScale;
        gameController = FindObjectOfType<GameController>();
    }
    
    public void CutBlock(float overlapX, float overlapZ, Vector3 previousPosition)
    {
        Vector3 currentScale = transform.localScale;
        Vector3 currentPosition = transform.position;
        
        // حساب الأبعاد الجديدة بناءً على التداخل
        float newScaleX = Mathf.Max(0.1f, overlapX);
        float newScaleZ = Mathf.Max(0.1f, overlapZ);
        
        if (newScaleX < 0.2f || newScaleZ < 0.2f)
        {
            if (gameController != null)
            {
                gameController.GameOver();
            }
            return;
        }
        
        // تعديل الحجم
        transform.localScale = new Vector3(newScaleX, currentScale.y, newScaleZ);
        
        // حساب الإزاحة لتوسط الجزء المتبقي
        float offsetX = 0f;
        float offsetZ = 0f;
        
        if (currentScale.x > newScaleX)
        {
            offsetX = (currentScale.x - newScaleX) / 2f;
            // تحديد الاتجاه بناءً على موضع الكتلة السابقة
            if (currentPosition.x > previousPosition.x)
            {
                offsetX = -offsetX;
            }
        }
        
        if (currentScale.z > newScaleZ)
        {
            offsetZ = (currentScale.z - newScaleZ) / 2f;
            if (currentPosition.z > previousPosition.z)
            {
                offsetZ = -offsetZ;
            }
        }
        
        transform.position = new Vector3(
            currentPosition.x + offsetX,
            currentPosition.y,
            currentPosition.z + offsetZ
        );
    }
}
