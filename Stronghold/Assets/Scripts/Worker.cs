using UnityEngine;

public class Worker : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 1.2f;
    [SerializeField] private float wanderRadius = 0.8f;
    [SerializeField] private float arrivalDistance = 0.08f;

    private Transform group;
    private Vector3 targetPosition;
    private bool isMining;
    private bool isFollowingGroup;
    private Vector3 groupOffset;

    public void Initialize(Transform groupTransform)
    {
        group = groupTransform;
        PickNewTarget();
    }

    private void Update()
    {
        if (group == null)
        {
            return;
        }

        if (isFollowingGroup)
        {
            targetPosition = group.position + groupOffset;
        }

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPosition) <= arrivalDistance)
        {
            if (!isMining && !isFollowingGroup)
            {
                PickNewTarget();
            }
        }
    }

    public void FollowGroup()
    {
        isMining = false;
        isFollowingGroup = true;
        groupOffset = transform.position - group.position;
    }

    public void StopFollowingGroup()
    {
        if (!isFollowingGroup)
        {
            return;
        }

        isFollowingGroup = false;
        PickNewTarget();
    }

    public void SetMiningPosition(Vector3 position)
    {
        isFollowingGroup = false;
        isMining = true;
        targetPosition = position;
    }

    public bool HasReachedMiningPosition()
    {
        return isMining && Vector3.Distance(transform.position, targetPosition) <= arrivalDistance;
    }

    public void ResumeWandering()
    {
        isFollowingGroup = false;
        isMining = false;
        PickNewTarget();
    }

    private void PickNewTarget()
    {
        Vector2 randomOffset = Random.insideUnitCircle * wanderRadius;

        targetPosition = group.position + new Vector3(randomOffset.x, randomOffset.y, 0f); 
    }

    public void Die()
    {
        Destroy(gameObject);
    }
}
