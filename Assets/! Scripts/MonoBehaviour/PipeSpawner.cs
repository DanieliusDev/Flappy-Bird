using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    [field: SerializeField]
    public GameObject PipeSprite { get; set; }
    [field: SerializeField]
    public float SpawnDistance { get; set; } = 5f;
    [field: SerializeField]
    public float SpawnXPosition { get; set; } = 10f;
    [field: SerializeField]
    public float MaxSpawnXOffset { get; set; } = 5f;
    [field: SerializeField]
    public float MinSpawnYPosition { get; set; } = 2f;
    [field: SerializeField]
    public float MaxSpawnYPosition { get; set; } = 8f;

    private GameObject lastSpawnedPipe;

    private void Update()
    {
        if (lastSpawnedPipe == null || (lastSpawnedPipe.transform.position.x < (SpawnXPosition - SpawnDistance)))
            SpawnPipe();
    }

    private void SpawnPipe()
    {
        float randomX = SpawnXPosition + (lastSpawnedPipe != null ? Random.Range(0, MaxSpawnXOffset) : 0);
        float randomY = Random.Range(MinSpawnYPosition, MaxSpawnYPosition);
        Vector3 spawnPos = new Vector2(randomX, randomY);

        lastSpawnedPipe = Instantiate(PipeSprite, spawnPos, Quaternion.identity);
    }
}

