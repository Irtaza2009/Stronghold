using System.Collections.Generic;
using UnityEngine;

public class EnemyGroupSpawner : MonoBehaviour
{
    private sealed class RoamingGroup
    {
        public Enemy[] enemies;
    }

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
    private readonly List<RoamingGroup> roamingGroups = new List<RoamingGroup>();

    private void Start()
    {
        spawnTimer = Random.Range(minSpawnInterval, maxSpawnInterval);
    }

    private void Update()
    {
        UpdateRoamingGroups();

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
        Enemy[] enemies = new Enemy[groupSize];
        bool isRoamingGroup = true;

        for (int i = 0; i < groupSize; i++)
        {
            Vector2 offset = Random.insideUnitCircle * groupRadius;
            Vector3 spawnPosition = spawnCenter + new Vector3(offset.x, offset.y, 0f);
            GameObject enemyObject = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
            Enemy enemy = enemyObject.GetComponent<Enemy>();

            enemy.SetCastle(castle);
            enemies[i] = enemy;
            isRoamingGroup &= enemy.IsRoaming;
        }

        if (isRoamingGroup && enemies.Length > 0)
        {
            roamingGroups.Add(new RoamingGroup { enemies = enemies });
            SetGroupRoamTargets(enemies);
        }
    }

    private void UpdateRoamingGroups()
    {
        for (int i = roamingGroups.Count - 1; i >= 0; i--)
        {
            Enemy[] enemies = roamingGroups[i].enemies;
            bool hasLivingEnemies = false;
            bool allEnemiesHaveArrived = true;

            foreach (Enemy enemy in enemies)
            {
                if (enemy == null)
                {
                    continue;
                }

                hasLivingEnemies = true;
                if (!enemy.HasReachedRoamTarget())
                {
                    allEnemiesHaveArrived = false;
                }
            }

            if (!hasLivingEnemies)
            {
                roamingGroups.RemoveAt(i);
            }
            else if (allEnemiesHaveArrived)
            {
                SetGroupRoamTargets(enemies);
            }
        }
    }

    private void SetGroupRoamTargets(Enemy[] enemies)
    {
        Vector3 groupTarget = new Vector3(
            Random.Range(-battlefieldHalfSize.x, battlefieldHalfSize.x),
            Random.Range(-battlefieldHalfSize.y, battlefieldHalfSize.y),
            0f
        );

        foreach (Enemy enemy in enemies)
        {
            if (enemy != null)
            {
                Vector2 offset = Random.insideUnitCircle * groupRadius;
                enemy.SetRoamTarget(groupTarget + new Vector3(offset.x, offset.y, 0f));
            }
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
