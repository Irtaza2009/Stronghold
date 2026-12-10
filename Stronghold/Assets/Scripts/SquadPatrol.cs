using UnityEngine;

public class SquadPatrol : MonoBehaviour
{
    [Header("Patrol Flags")]
    [SerializeField] private Transform[] flags;

    [Header("Soldiers")]
    [SerializeField] private Transform soldiersParent;

    [Header("Squad Movement")]
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float arrivalDistance = 0.15f;

    [Header("Formation")]
    [SerializeField] private float formationRadius = 0.65f;
    [SerializeField] private float formationChangeAmount = 0.2f;

    private SquadSoldier[] soldiers;
    private Vector3[] formationOffsets;

    private int currentFlagIndex;

    public void Initialize()
    {
        foreach (Transform flag in flags)
        {
            if (flag != null)
            {
                flag.SetParent(null, true);
            }
        }

        soldiers = soldiersParent.GetComponentsInChildren<SquadSoldier>();

        foreach (SquadSoldier soldier in soldiers)
        {
            soldier.transform.SetParent(null, true);
        }

        foreach (SquadSoldier soldier in soldiers)
        {
            soldier.Initialize(soldiers);
        }

        GenerateFormation();

        currentFlagIndex = 0;
    }

    private void Update()
    {
        if (soldiers == null)
        {
            return;
        }

        bool hasLivingSoldier = false;

        foreach (SquadSoldier soldier in soldiers)
        {
            if (soldier != null)
            {
                hasLivingSoldier = true;
                break;
            }
        }

        if (!hasLivingSoldier)
        {
            if (flags != null)
            {
                foreach (Transform flag in flags)
                {
                    if (flag != null)
                    {
                        Destroy(flag.gameObject);
                    }
                }
            }

            Destroy(gameObject);
            return;
        }

        if (flags == null || flags.Length == 0)
            return;

        Transform target = flags[currentFlagIndex];

        if (target == null)
            return;

        Vector3 direction = target.position - transform.position;
        direction.z = 0f;

        if (direction.magnitude <= arrivalDistance)
        {
            currentFlagIndex = (currentFlagIndex + 1) % flags.Length;
            GenerateFormation();
            return;
        }

        direction.Normalize();

        transform.position += direction * moveSpeed * Time.deltaTime;

        for (int i = 0; i < soldiers.Length; i++)
        {
            if (soldiers[i] == null)
            {
                continue;
            }

            Vector3 offset = formationOffsets[i];

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
            Vector3 rotatedOffset = Quaternion.Euler(0f, 0f, angle) * offset;

            soldiers[i].SetDestination(transform.position + rotatedOffset);
        }
    }

    private void GenerateFormation()
    {
        formationOffsets = new Vector3[soldiers.Length];

        for (int i = 0; i < soldiers.Length; i++)
        {
            Vector2 randomPosition = Random.insideUnitCircle * formationRadius;

            formationOffsets[i] = new Vector3(
                randomPosition.x,
                randomPosition.y,
                0f
            );

            formationOffsets[i] += (Vector3)(Random.insideUnitCircle * formationChangeAmount);
        }
    }
}
