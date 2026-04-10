using UnityEngine;

public class BlockSpawner : MonoBehaviour
{
    public GameObject blockPrefab;
    public float spawnHeight = 1f;
    public float moveSpeed = 5f;
    public float moveRange = 3f;
    
    private Vector3 currentSpawnPosition;
    private int blocksSpawned = 0;
    private Color[] blockColors;
    private int colorIndex = 0;
    
    void Start()
    {
        blockColors = new Color[]
        {
            new Color(1f, 0.6f, 0.6f),
            new Color(0.6f, 1f, 0.6f),
            new Color(0.6f, 0.6f, 1f),
            new Color(1f, 1f, 0.6f),
            new Color(1f, 0.6f, 1f),
            new Color(0.6f, 1f, 1f)
        };
        
        currentSpawnPosition = transform.position;
        SpawnFirstBlock();
    }
    
    void SpawnFirstBlock()
    {
        GameObject block = Instantiate(blockPrefab, currentSpawnPosition, Quaternion.identity);
        Renderer renderer = block.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = blockColors[0];
        }
        
        Block blockScript = block.GetComponent<Block>();
        if (blockScript != null)
        {
            blockScript.StopMoving();
        }
        
        blocksSpawned++;
    }
    
    public void SpawnNextBlock(Vector3 previousPosition, Vector3 previousScale)
    {
        currentSpawnPosition = new Vector3(
            previousPosition.x,
            previousPosition.y + spawnHeight,
            previousPosition.z
        );
        
        GameObject block = Instantiate(blockPrefab, currentSpawnPosition, Quaternion.identity);
        
        // تعيين حجم الكتلة الجديدة نفس حجم السابقة
        block.transform.localScale = previousScale;
        
        Renderer renderer = block.GetComponent<Renderer>();
        if (renderer != null)
        {
            colorIndex = (colorIndex + 1) % blockColors.Length;
            renderer.material.color = blockColors[colorIndex];
        }
        
        Block blockScript = block.GetComponent<Block>();
        if (blockScript != null)
        {
            blockScript.moveSpeed = moveSpeed + (blocksSpawned * 0.2f); // زيادة السرعة مع كل كتلة
        }
        
        blocksSpawned++;
    }
}
