using UnityEngine;

public class MovingBlock : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float moveRange = 4f;
    public Vector2 moveDirection = Vector2.right; // اتجاه الحركة (X أو Z)
    
    private Vector3 startPosition;
    private bool isMoving = true;
    private float currentTime = 0f;
    
    void Start()
    {
        startPosition = transform.position;
    }
    
    void Update()
    {
        if (!isMoving) return;
        
        currentTime += Time.deltaTime * moveSpeed;
        
        // حركة ذهاب وإياب باستخدام Sin
        float movement = Mathf.Sin(currentTime) * moveRange;
        
        Vector3 newPosition = startPosition;
        
        if (moveDirection == Vector2.right)
        {
            newPosition.x += movement;
        }
        else if (moveDirection == Vector2.up)
        {
            newPosition.z += movement;
        }
        
        transform.position = newPosition;
    }
    
    public void StopMovement()
    {
        isMoving = false;
    }
    
    public void SetStartPosition(Vector3 position)
    {
        startPosition = position;
    }
    
    public Vector3 GetCurrentPosition()
    {
        return transform.position;
    }
}
