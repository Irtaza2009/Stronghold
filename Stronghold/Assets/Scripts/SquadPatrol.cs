using UnityEngine;

public class SquadPatrol : MonoBehaviour
{
    [Header("Patrol Flags")]
    [SerializeField] private Transform[] flags;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float turnSpeed = 360f;
    [SerializeField] private float arrivalDistance = 0.15f;

    private int currentFlagIndex;

    public void Initialize()
    {
        // unparenting flags
        foreach (Transform flag in flags)
        {
            if (flag != null)
            {
                flag.SetParent(null, true);
            }
        }
        currentFlagIndex = 0;
    }

    private void Update()
    {
        if (flags.Length == 0 || flags == null)
        {
            return;
        }

        Transform target = flags[currentFlagIndex];

        if (target == null)
        {
            return;
        }

        Vector3 direction = target.position - transform.position;
        direction.z = 0f;

        if (direction.magnitude <= arrivalDistance)
        {
            currentFlagIndex = (currentFlagIndex + 1) % flags.Length;
            return;
        }

        transform.position += direction.normalized * moveSpeed * Time.deltaTime;

        float targetAngle =
            Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;

        float newAngle = Mathf.MoveTowardsAngle(
            transform.eulerAngles.z,
            targetAngle,
            turnSpeed * Time.deltaTime
        );

        transform.rotation = Quaternion.Euler(0f, 0f, newAngle); 
    }
}
