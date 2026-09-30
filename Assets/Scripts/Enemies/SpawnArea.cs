using UnityEngine;

public class SpawnArea : MonoBehaviour
{
    [SerializeField] private Vector2 areaSize = new Vector2(10, 10);

    public Vector3 GetRandomSpawnPosition()
    {
        float halfWidth = areaSize.x / 2;
        float halfHeight = areaSize.y / 2;
        
        float randomX = Random.Range(-halfWidth, halfWidth);
        float randomY = Random.Range(-halfHeight, halfHeight);
        
        Vector3 randomPoint = transform.position + new Vector3(randomX, randomY, 0);
        return randomPoint;
    }
    
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, new Vector2(areaSize.x, areaSize.y));
    }
}
