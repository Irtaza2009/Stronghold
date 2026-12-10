using UnityEngine;

public class SquadSoldier : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float turnSpeed = 540f;
    [SerializeField] private float arrivalDistance = 0.08f;

    [Header("Separation")]
    [SerializeField] private float separationDistance = 0.45f;
    [SerializeField] private float separationStrength = 1.2f;

    [Header("Combat")]
    [SerializeField] private int enemiesToKill = 3;
    
    private int enemiesKilled;
    private SquadSoldier[] squadmates;
    private Vector3 destination;
    private float personalMoveSpeed;
    private bool hasDestination;

    public void Initialize(SquadSoldier[] soldiers)
    {
        squadmates = soldiers;
        personalMoveSpeed = moveSpeed * Random.Range(0.9f, 1.1f);
    }

    public void SetDestination(Vector3 newDestination)
    {
        destination = newDestination;
        hasDestination = true;
    }

    private void Update()
    {
        if (!hasDestination)
        {
            return;
        }

        Vector3 direction = destination - transform.position;
        direction.z = 0f;

        if (direction.magnitude <= arrivalDistance)
        {
            direction = Vector3.zero;
        }
        else
        {
            direction.Normalize();
        }

        Vector3 separation = CalculateSeparation();

        Vector3 movementDirection = direction + separation * separationStrength;

        if (movementDirection.sqrMagnitude > 0.001f)
        {
            movementDirection.Normalize();

            transform.position += movementDirection * personalMoveSpeed * Time.deltaTime;

            float targetAngle = Mathf.Atan2(movementDirection.y, movementDirection.x) * Mathf.Rad2Deg - 90f;

            float newAngle = Mathf.MoveTowardsAngle(transform.eulerAngles.z, targetAngle, turnSpeed * Time.deltaTime);

            transform.rotation = Quaternion.Euler(0f, 0f, newAngle);
        }
    }

    private Vector3 CalculateSeparation()
    {
        Vector3 force = Vector3.zero;

        if (squadmates == null)
        {
            return force;
        }

        foreach (SquadSoldier soldier in squadmates)
        {
            if (soldier == null || soldier == this)
            {
                continue;
            }

            Vector3 difference = transform.position - soldier.transform.position;
            difference.z = 0f;

            float distance = difference.magnitude;

            if (distance > 0f && distance < separationDistance)
            {
                force += difference.normalized * (1f - distance / separationDistance);
            }
        }

        return force;
    }

    public void RegisterKill()
    {
        enemiesKilled++;

        if (enemiesKilled >= enemiesToKill)
        {
            Destroy(gameObject);
        }
    }
}
