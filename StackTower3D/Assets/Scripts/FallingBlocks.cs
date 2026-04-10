using UnityEngine;

public class FallingBlocks : MonoBehaviour
{
    private bool isFalling = false;
    private float fallSpeed = 10f;
    
    void Update()
    {
        if (isFalling)
        {
            transform.position += Vector3.down * fallSpeed * Time.deltaTime;
            
            // تدمير الكتلة إذا سقطت بعيداً
            if (transform.position.y < -10f)
            {
                Destroy(gameObject);
            }
        }
    }
    
    public void StartFalling()
    {
        isFalling = true;
        
        // تعطيل Collider لمنع التفاعلات
        Collider collider = GetComponent<Collider>();
        if (collider != null)
        {
            collider.enabled = false;
        }
    }
}
