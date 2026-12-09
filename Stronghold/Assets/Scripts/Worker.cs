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

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPosition) <= arrivalDistance)
        {
            PickNewTarget();
        }
    }

    public void SetMiningPosition(Vector3 position)
    {
        isMining = true;
        targetPosition = position;
    }

    public void ResumeWandering()
    {
        isMining = false;
        PickNewTarget();
    }

    private void PickNewTarget()
    {
        Vector2 randomOffset = Random.insideUnitCircle * wanderRadius;

        targetPosition = group.position + new Vector3(randomOffset.x, randomOffset.y, 0f); 
    }
}
