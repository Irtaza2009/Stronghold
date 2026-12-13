using UnityEngine;

public class Enemy : MonoBehaviour
{
    public enum MovementType
    {
        MoveToCastle,
        Roam
    }

    [Header("Movement Type")]
    [SerializeField] private MovementType movementType;

    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private Transform castle;

    [Header("Roaming")]
    [SerializeField] private float arrivalDistance = 0.2f;

    [Header("Worker Combat")]
    [SerializeField] private int minWorkersToKill = 2;
    [SerializeField] private int maxWorkersToKill = 3;

    private CastleHealth castleHealth;
    private float currentHealth;
    private int workersToKill;
    private int workersKilled;

    private Vector3 roamTarget;

    private WaveManager waveManager;
    private int waveNumber;
    private bool isDead;

    public bool IsRoaming => movementType == MovementType.Roam;

    private void Awake()
    {
        currentHealth = maxHealth;

        workersToKill = Random.Range(
            minWorkersToKill,
            maxWorkersToKill + 1
        );

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
    }

    public void SetWaveManager(WaveManager manager, int enemyWaveNumber)
    {
        waveManager = manager;
        waveNumber = enemyWaveNumber;
    }

    public void SetRoamTarget(Vector3 target)
    {
        roamTarget = target;
    }

    public bool HasReachedRoamTarget()
    {
        Vector3 direction = roamTarget - transform.position;
        direction.z = 0f;
        return direction.magnitude <= arrivalDistance;
    }

    public void SetCastle(Transform target)
    {
        castle = target;
        castleHealth = castle.GetComponent<CastleHealth>();
    }

    private void Update()
    {
        if (movementType == MovementType.MoveToCastle)
        {
            MoveTowardsCastle();
        }
        else
        {
            Roam();
        }
    }

    private void MoveTowardsCastle()
    {
        if (castle == null)
            return;

        Vector3 direction = castle.position - transform.position;
        direction.z = 0f;

        if (direction.magnitude <= 0.7f)
        {
            if (castleHealth != null)
            {
                castleHealth.TakeDamage(1);
            }
            Die();
            return;
        }

        Move(direction);
    }

    private void Roam()
    {
        Vector3 direction = roamTarget - transform.position;
        direction.z = 0f;

        if (direction.magnitude <= arrivalDistance)
        {
            return;
        }

        if (castle != null)
        {
            Vector3 castleDirection = castle.position - transform.position;
            castleDirection.z = 0f;

            if (castleDirection.magnitude <= 0.7f)
            {
                if (castleHealth != null)
                {
                    castleHealth.TakeDamage(1);
                }
                Die();
                return;
            }
        }

        Move(direction);
    }

    private void Move(Vector3 direction)
    {
        transform.position += direction.normalized *
                              moveSpeed *
                              Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (isDead)
            return;

        SquadSoldier soldier = col.GetComponent<SquadSoldier>();

        if (soldier != null)
        {
            soldier.RegisterKill();
            Die();
            return;
        }

        Worker worker = col.GetComponent<Worker>();

        if (worker != null)
        {
            worker.Die();
            workersKilled++;

            Debug.Log($"Enemy killed {workersKilled}/{workersToKill} workers.");

            if (workersKilled >= workersToKill)
                Die();
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead)
        {
            return;
        }
        currentHealth -= damage;

        if (currentHealth <= 0f)
            Die();
    }

    private void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;

        if (waveManager != null)
        {
            waveManager.EnemyDefeated(waveNumber);
        }

        Destroy(gameObject);
    }
}
