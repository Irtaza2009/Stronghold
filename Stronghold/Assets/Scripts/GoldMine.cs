using UnityEngine;

public class GoldMine : MonoBehaviour
{
    [Header("Mining")]
    [SerializeField] private int goldReserve = 100;
    [SerializeField] private int goldPerWorkerPerSecond = 1;
    [SerializeField] private float workerFormationRadius = 0.85f;

    private GoldMineSpawner spawner;

    private Worker[] assignedWorkers;
    private GoldWallet wallet;

    private float miningTimer;
    private bool isBeingMined;

    public void StartMining(Worker[] workers, GoldWallet goldWallet)
    {
        if (isBeingMined || workers.Length == 0)
        {
            return;
        }

        assignedWorkers = workers;
        wallet = goldWallet;
        isBeingMined = true;

        for (int i = 0; i < assignedWorkers.Length; i++)
        {
            float angle = i * Mathf.PI * 2f / assignedWorkers.Length;

            Vector3 offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * workerFormationRadius;
            assignedWorkers[i].SetMiningPosition(transform.position + offset);
        }

        Debug.Log($"Started mining with {assignedWorkers.Length} workers.");
    }

    private void Update()
    {
        if (!isBeingMined)
        {
            return;
        }

        miningTimer += Time.deltaTime;

        if (miningTimer >= 1f)
        {
            miningTimer = 0f;
            ProduceGold();
        }
    }

    public void ProduceGold()
    {
        int production = Mathf.Min(assignedWorkers.Length * goldPerWorkerPerSecond, goldReserve);
        goldReserve -= production;
        wallet.AddGold(production);

        Debug.Log($"Produced {production} gold. Remaining reserve: {goldReserve}");

        if (goldReserve <= 0)
        {
            Deplete();
        }
    }

    public void Deplete()
    {
        Debug.Log("Gold mine depleted.");

        foreach (Worker worker in assignedWorkers)
        {
            worker.ResumeWandering();
        }

        spawner.MineDepleted();
        Destroy(gameObject);
    }

    public void StopMining()
    {
        if (!isBeingMined)
        {
            return;
        }

        isBeingMined = false;

        foreach (Worker worker in assignedWorkers)
        {
            worker.ResumeWandering();
        }
    }

    public void Initialize(int reserve, GoldMineSpawner mineSpawner)
    {
        goldReserve = reserve;
        spawner = mineSpawner;
    }
}
