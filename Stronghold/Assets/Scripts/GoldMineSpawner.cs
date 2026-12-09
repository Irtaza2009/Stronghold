using System.Collections;
using UnityEngine;

public class GoldMineSpawner : MonoBehaviour
{
    [Header("Mine Settings")]
    [SerializeField] private GameObject goldMinePrefab;
    [SerializeField] private int maxMines = 3;
    [SerializeField] private int minGoldReserve = 50;
    [SerializeField] private int maxGoldReserve = 100;

    [Header("Spawn Settings")]
    [SerializeField] private Vector2 spawnAreaSize = new Vector2(14f, 7f);
    [SerializeField] private float castleSafeRadius = 2f;
    [SerializeField] private float mineSafeRadius = 2f;
    [SerializeField] private float responseDelay = 3f;


    private int activeMines;

    private void Start()
    {
        for (int i = 0; i < maxMines; i++)
        {
            SpawnMine();
        }
    }

    public void MineDepleted()
    {
        activeMines--;
        StartCoroutine(SpawnReplacement());
    }

    private IEnumerator SpawnReplacement()
    {
        yield return new WaitForSeconds(responseDelay);

        SpawnMine();
    }

    private void SpawnMine()
    {
        Vector3 position = GetRandomSpawnPosition();

        GameObject mine = Instantiate(goldMinePrefab, position, Quaternion.identity);

        GoldMine goldMine = mine.GetComponent<GoldMine>();

        int reserve = Random.Range(Mathf.CeilToInt(minGoldReserve/5), Mathf.FloorToInt(maxGoldReserve/5) + 1) * 5;
        goldMine.Initialize(reserve, this);

        activeMines++;
    }

    private Vector3 GetRandomSpawnPosition()
    {
        Vector3 position;

        do
        {
            position = new Vector3(
                Random.Range(-spawnAreaSize.x / 2f, spawnAreaSize.x / 2f),
                Random.Range(-spawnAreaSize.y / 2f, spawnAreaSize.y / 2f),
                0f
            );
        }
        while (
            Vector2.Distance(position, Vector2.zero) < castleSafeRadius ||
            Physics2D.OverlapCircle(position, mineSafeRadius) != null
        );

        return position;
    }



}
