using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private Transform castle;

    private float currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;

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
