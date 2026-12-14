using UnityEngine;

public class WorkerGroup : MonoBehaviour
{
    [Header("Workers")]
    [SerializeField] private Transform workersParent;
    
    [Header("Selection")]
    [SerializeField] private float selectionRadius = 1.2f;
    [SerializeField] private LineRenderer selectionCircle;

    [SerializeField] private GoldWallet goldWallet;

    private GoldMine currentMine;
    private Worker[] workers;
    private Camera mainCamera;

    private bool isSelected;
    private bool isDragging;

    private Vector3 dragOffset;

    public void Initialize(GoldWallet  wallet)
    {
        goldWallet = wallet;
    }

    private void Start()
    {
        mainCamera = Camera.main;
        workers = workersParent.GetComponentsInChildren<Worker>();

        foreach (Worker worker in workers)
        {
            worker.Initialize(transform);
        }

        selectionCircle.enabled = false;
        DrawSelectionCircle();
        TryStartMining();
    }

    private void Update()
    {
        if (workers != null && !HasLivingWorkers())
        {
            Destroy(transform.root.gameObject);
            return;
        }

        HandleInput();
    }

    private bool HasLivingWorkers()
    {
        foreach (Worker worker in workers)
        {
            if (worker != null)
            {
                return true;
            }
        }

        return false;
    }

    private void HandleInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mouseWorld = GetMouseWorldPosition();
            
            if (Vector2.Distance(mouseWorld, transform.position) <= selectionRadius)
            {
                if (currentMine != null)
                {
                    currentMine.StopMining();
                    currentMine = null;
                }

                Select();
                isDragging = true;
                SetWorkersFollowingGroup(true);

                dragOffset = transform.position - mouseWorld;
            }
            else
            {
                Deselect();
            }
        }

        if (Input.GetMouseButton(0) && isDragging)
        {
            Vector3 mouseWorld = GetMouseWorldPosition();
            transform.position = mouseWorld + dragOffset;
        }
        
        if (Input.GetMouseButtonUp(0))
        {
            if (isDragging)
            {
                SetWorkersFollowingGroup(false);
                TryStartMining();
            }
            isDragging = false;
        }
        
    }

    private void Select()
    {
        isSelected = true;
        selectionCircle.enabled = true;
    }

    private void Deselect()
    {
        isSelected = false;
        isDragging = false;
        selectionCircle.enabled = false;
    }

    private Vector3 GetMouseWorldPosition()
    {
        Vector3 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0f;
        return mousePosition;
    }

    private void DrawSelectionCircle()
    {
        selectionCircle.positionCount = 65;

        for (int i = 0; i < 65; i++)
        {
            float angle = i * Mathf.PI * 2f / 64f;
            Vector3 point = new Vector3(Mathf.Cos(angle) * selectionRadius, Mathf.Sin(angle) * selectionRadius, 0f);
            selectionCircle.SetPosition(i, point);
        }
    }

    private void TryStartMining()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, selectionRadius);

        foreach (Collider2D hit in hits)
        {
            GoldMine mine = hit.GetComponent<GoldMine>();
            if (mine == null)
            {
                continue;
            }

            mine.StartMining(workers, goldWallet);
            currentMine = mine;
            return;
        }
    }

    private void SetWorkersFollowingGroup(bool shouldFollow)
    {
        foreach (Worker worker in workers)
        {
            if (worker == null)
            {
                continue;
            }

            if (shouldFollow)
            {
                worker.FollowGroup();
            }
            else
            {
                worker.StopFollowingGroup();
            }
        }
    }
}
