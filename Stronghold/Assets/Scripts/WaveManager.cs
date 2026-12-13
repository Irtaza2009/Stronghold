using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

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
    [SerializeField] private float minWaveDuration = 18f;
    [SerializeField] private float maxWaveDuration = 22f;

    [Header("UI")]
    [SerializeField] private TMP_Text waveText;
    [SerializeField] private TMP_Text enemiesText;
    [SerializeField] private TMP_Text countdownText;

    private int currentWave;
    private int activeEnemies;
    private readonly Dictionary<int, int> enemiesByWave = new Dictionary<int, int>();
    private float countdown;
    private bool isPreparing;

    private void Start()
    {
        StartCoroutine(WaveLoop());
    }

    private void Update()
    {
        UpdateUI();
    }

    private IEnumerator WaveLoop()
    {
        while (true)
        {
            isPreparing = false;
            countdown = 0f;
            currentWave++;
            Debug.Log($"Starting Wave {currentWave}");

            float waveEndTime = Time.time + Random.Range(minWaveDuration, maxWaveDuration);
            int gruntGroups = 1 + (currentWave - 1) / 2;

            int runnerGroups = currentWave >= 2 ? 1 + (currentWave - 2) / 3 : 0;

            int raiderGroups = currentWave >= 3 ? 1 + (currentWave - 3) / 3 : 0;
            List<EnemyGroupSpawner> groupSpawners = new List<EnemyGroupSpawner>();
            AddSpawners(groupSpawners, gruntSpawner, gruntGroups);
            AddSpawners(groupSpawners, runnerSpawner, runnerGroups);
            AddSpawners(groupSpawners, raiderSpawner, raiderGroups);

            for (int i = 0; i < groupSpawners.Count && Time.time < waveEndTime; i++)
            {
                if (i > 0 && GetActiveEnemiesForWave(currentWave) == 0)
                {
                    break;
                }

                groupSpawners[i].SpawnGroup(this);

                if (i < groupSpawners.Count - 1)
                {
                    float delayEndTime = Time.time + Random.Range(minGroupSpawnDelay, maxGroupSpawnDelay);
                    while (Time.time < delayEndTime &&
                           Time.time < waveEndTime &&
                           GetActiveEnemiesForWave(currentWave) > 0)
                    {
                        yield return null;
                    }
                }
            }

            while (GetActiveEnemiesForWave(currentWave) > 0 && Time.time < waveEndTime)
            {
                yield return null;
            }

            Debug.Log($"Wave {currentWave} completed. Next wave in {preparationTime} seconds.");

            isPreparing = true;
            countdown = preparationTime;

            while (countdown > 0f)
            {
                countdown -= Time.deltaTime;
                yield return null;
            }
        }
    }

    public int RegisterEnemySpawned()
    {
        activeEnemies++;
        if (!enemiesByWave.ContainsKey(currentWave))
        {
            enemiesByWave[currentWave] = 0;
        }

        enemiesByWave[currentWave]++;
        return currentWave;
    }

    public void EnemyDefeated(int waveNumber)
    {
        activeEnemies = Mathf.Max(0, activeEnemies - 1);
        if (enemiesByWave.ContainsKey(waveNumber))
        {
            enemiesByWave[waveNumber] = Mathf.Max(0, enemiesByWave[waveNumber] - 1);
        }
    }

    private static void AddSpawners(List<EnemyGroupSpawner> groupSpawners, EnemyGroupSpawner spawner, int count)
    {
        for (int i = 0; i < count; i++)
        {
            groupSpawners.Add(spawner);
        }
    }

    private int GetActiveEnemiesForWave(int waveNumber)
    {
        return enemiesByWave.TryGetValue(waveNumber, out int count) ? count : 0;
    }

    private void UpdateUI()
    {
        waveText.text = $"Wave: {currentWave}";
        enemiesText.text = $"Enemies Remaining: {activeEnemies}";

        if (isPreparing)
        {
            countdownText.text = $"Next Wave In: {Mathf.CeilToInt(countdown)}s";
        }
        else
        {
            countdownText.text = "";
        }
    }
}
