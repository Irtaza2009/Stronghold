using UnityEngine;
using System.Collections;

public class WaveManager : MonoBehaviour
{
    [Header("Enemy Spawners")]
    [SerializeField] private EnemyGroupSpawner gruntSpawner;
    [SerializeField] private EnemyGroupSpawner runnerSpawner;
    [SerializeField] private EnemyGroupSpawner raiderSpawner;

    [Header("Wave Settings")]
    [SerializeField] private float minGroupSpawnDelay = 1.5f;
    [SerializeField] private float maxGroupSpawnDelay = 2.5f;
    [SerializeField] private float preparationTime = 8f;

    private int currentWave;
    private int activeEnemies;

    private void Start()
    {
        StartCoroutine(WaveLoop());
    }

    private IEnumerator WaveLoop()
    {
        while (true)
        {
            currentWave++;
            Debug.Log($"Starting Wave {currentWave}");

            int gruntGroups = 1 + (currentWave - 1) / 2;

            int runnerGroups = currentWave >= 2 ? 1 + (currentWave - 2) / 3 : 0;

            int raiderGroups = currentWave >= 3 ? 1 + (currentWave - 3) / 3 : 0;
            int groupsRemaining = gruntGroups + runnerGroups + raiderGroups;

            // grunts

            for (int i = 0; i < gruntGroups; i++)
            {
                gruntSpawner.SpawnGroup(this);
                groupsRemaining--;
                if (groupsRemaining > 0)
                    yield return new WaitForSeconds(Random.Range(minGroupSpawnDelay, maxGroupSpawnDelay));
            }

            // runners
            for (int i = 0; i < runnerGroups; i++)
            {
                runnerSpawner.SpawnGroup(this);
                groupsRemaining--;
                if (groupsRemaining > 0)
                    yield return new WaitForSeconds(Random.Range(minGroupSpawnDelay, maxGroupSpawnDelay));
            }

            // raiders
            for (int i = 0; i < raiderGroups; i++)
            {
                raiderSpawner.SpawnGroup(this);
                groupsRemaining--;
                if (groupsRemaining > 0)
                    yield return new WaitForSeconds(Random.Range(minGroupSpawnDelay, maxGroupSpawnDelay));
            }

            while (activeEnemies > 0)
            {
                yield return null;
            }

            Debug.Log($"Wave {currentWave} completed. Next wave in {preparationTime} seconds.");
            yield return new WaitForSeconds(preparationTime);
        }
    }

    public void RegisterEnemySpawned()
    {
        activeEnemies++;
    }

    public void EnemyDefeated()
    {
        activeEnemies = Mathf.Max(0, activeEnemies - 1);
    }
}
