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
    private bool workersHaveArrived;

    public void StartMining(Worker[] workers, GoldWallet goldWallet)
    {
        if (isBeingMined)
        {
            return;
        }

        assignedWorkers = (Worker[])workers.Clone();
        RemoveDestroyedWorkers();
        if (assignedWorkers.Length == 0)
        {
            assignedWorkers = null;
            return;
        }

        wallet = goldWallet;
        isBeingMined = true;

        for (int i = 0; i < assignedWorkers.Length; i++)
        {
            float angle = i * Mathf.PI * 2f / assignedWorkers.Length;

            Vector3 offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * workerFormationRadius;
            assignedWorkers[i].SetMiningPosition(transform.position + offset);
        }

        Debug.Log($"Workers are moving to mine with {assignedWorkers.Length} workers.");
    }

    private void Update()
    {
        if (!isBeingMined)
        {
            return;
        }

        RemoveDestroyedWorkers();
        if (assignedWorkers.Length == 0)
        {
            StopMining();
            return;
        }

        if (!workersHaveArrived)
        {
            foreach (Worker worker in assignedWorkers)
            {
                if (!worker.HasReachedMiningPosition())
                {
                    return;
                }
            }

            workersHaveArrived = true;
            Debug.Log($"Started mining with {assignedWorkers.Length} workers.");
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
            if (worker != null)
            {
                worker.ResumeWandering();
            }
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
        workersHaveArrived = false;
        miningTimer = 0f;

        foreach (Worker worker in assignedWorkers)
        {
            if (worker != null)
            {
                worker.ResumeWandering();
            }
        }

        assignedWorkers = null;
        wallet = null;
    }

    private void RemoveDestroyedWorkers()
    {
        int activeWorkerCount = 0;

        for (int i = 0; i < assignedWorkers.Length; i++)
        {
            if (assignedWorkers[i] != null)
            {
                assignedWorkers[activeWorkerCount] = assignedWorkers[i];
                activeWorkerCount++;
            }
        }

        if (activeWorkerCount != assignedWorkers.Length)
        {
            System.Array.Resize(ref assignedWorkers, activeWorkerCount);
        }
    }

    public void Initialize(int reserve, GoldMineSpawner mineSpawner)
    {
        goldReserve = reserve;
        spawner = mineSpawner;
    }
}
