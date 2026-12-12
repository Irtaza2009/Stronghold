using UnityEngine;

public class EnemyGroupSpawner : MonoBehaviour
{
    [Header("Enemy")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform castle;
    [SerializeField] private int groupSize = 10;

    [Header("Spawning")]
    [SerializeField] private float minSpawnInterval = 12f;
    [SerializeField] private float maxSpawnInterval = 16f;
    [SerializeField] private float spawnDistance = 1.5f;
    [SerializeField] private float groupRadius = 0.55f;

    [Header("Battlefield")]
    [SerializeField] private Vector2 battlefieldHalfSize = new Vector2(8f, 4.5f);
    
    private float spawnTimer = 0f;

    private void Start()
    {
        SpawnGroup();
        spawnTimer = Random.Range(minSpawnInterval, maxSpawnInterval);
    }

    private void Update()
    {
        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            SpawnGroup();
            spawnTimer = Random.Range(minSpawnInterval, maxSpawnInterval);
        }
    }

    private void SpawnGroup()
    {
        Vector3 spawnCenter = GetRandomSpawnPosition();

        for (int i = 0; i < groupSize; i++)
        {
            Vector2 offset = Random.insideUnitCircle * groupRadius;
            Vector3 spawnPosition = spawnCenter + new Vector3(offset.x, offset.y, 0f);
            GameObject enemyObject = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);

            enemyObject.GetComponent<Enemy>().SetCastle(castle);
        }
    }

    private Vector3 GetRandomSpawnPosition()
    {
        int side = Random.Range(0, 4);

        float x = Random.Range(-battlefieldHalfSize.x, battlefieldHalfSize.x);
        float y = Random.Range(-battlefieldHalfSize.y, battlefieldHalfSize.y);

        switch (side)
        {
            case 0: // top
                y = battlefieldHalfSize.y;
                break;
            case 1: // bottom
                y = -battlefieldHalfSize.y;
                break;
            case 2: // right
                x = battlefieldHalfSize.x;
                break;
            case 3: // left
                x = -battlefieldHalfSize.x;
                break;
        }

        return new Vector3(x, y, 0);
    }

}
