using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 10, -10);
    public float rotationSpeed = 2f;
    
    private float rotationAngle = 0f;
    
    void LateUpdate()
    {
        if (target != null)
        {
            // دوران الكاميرا حول البرج
            rotationAngle += rotationSpeed * Time.deltaTime;
            
            float x = Mathf.Sin(rotationAngle * Mathf.Deg2Rad) * offset.z;
            float z = Mathf.Cos(rotationAngle * Mathf.Deg2Rad) * offset.z;
            
            Vector3 newPosition = new Vector3(target.position.x + x, target.position.y + offset.y, target.position.z + z);
            transform.position = newPosition;
            transform.LookAt(target.position + Vector3.up * 5f);
        }
    }
}
