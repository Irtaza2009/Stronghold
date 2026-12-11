using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private Transform castle;

    [Header("Worker Combat")]
    [SerializeField] private int minWorkersToKill = 2;
    [SerializeField] private int maxWorkersToKill = 3;

    private float currentHealth;
    private int workersToKill;
    private int workersKilled;

    private void Awake()
    {
        currentHealth = maxHealth;

        workersToKill = Random.Range(minWorkersToKill, maxWorkersToKill + 1);

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
    }

    public void SetCastle(Transform target)
    {
        castle = target;
    }

    private void Update()
    {
        if (castle == null)
        {
            return;
        }

        Vector3 direction = castle.position - transform.position;
        direction.z = 0f;

        if (direction.magnitude > 0.1f)
        {
            transform.position += direction.normalized * moveSpeed * Time.deltaTime;
        }

    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        SquadSoldier soldier = col.GetComponent<SquadSoldier>();

        if (soldier != null)
        {
            soldier.RegisterKill();
            Die();
        }

        Worker worker = col.GetComponent<Worker>();

        if (worker != null)
        {
            worker.Die();
            workersKilled++;

            if (workersKilled >= workersToKill)
            {
                Die();
            }
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    private void Die()
    {
        Destroy(gameObject);
    }
}
