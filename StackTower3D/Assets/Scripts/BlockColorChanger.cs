using UnityEngine;

public class BlockColorChanger : MonoBehaviour
{
    private Renderer blockRenderer;
    private Color[] colors;
    private int colorIndex = 0;
    
    void Start()
    {
        blockRenderer = GetComponent<Renderer>();
        
        colors = new Color[]
        {
            new Color(1f, 0.5f, 0.5f), // أحمر فاتح
            new Color(0.5f, 1f, 0.5f), // أخضر فاتح
            new Color(0.5f, 0.5f, 1f), // أزرق فاتح
            new Color(1f, 1f, 0.5f), // أصفر فاتح
            new Color(1f, 0.5f, 1f), // بنفسجي فاتح
            new Color(0.5f, 1f, 1f), // سماوي فاتح
            new Color(1f, 0.75f, 0.5f), // برتقالي فاتح
            new Color(0.75f, 0.5f, 1f) // أرجواني فاتح
        };
    }
    
    public void SetColor(int index)
    {
        if (blockRenderer != null && index >= 0 && index < colors.Length)
        {
            blockRenderer.material.color = colors[index % colors.Length];
        }
    }
    
    public void SetRandomColor()
    {
        if (blockRenderer != null)
        {
            colorIndex = Random.Range(0, colors.Length);
            blockRenderer.material.color = colors[colorIndex];
        }
    }
    
    public void NextColor()
    {
        colorIndex = (colorIndex + 1) % colors.Length;
        SetColor(colorIndex);
    }
}
