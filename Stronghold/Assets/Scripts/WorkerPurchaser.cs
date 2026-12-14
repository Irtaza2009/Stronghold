using UnityEngine;
using UnityEngine.EventSystems;

public class WorkerPurchaser : MonoBehaviour
{
    [Header("Purchasing")]
    [SerializeField] private GameObject workerPrefab;
    [SerializeField] private int workersCost = 25;
    [SerializeField] private GoldWallet goldWallet;

    private Camera mainCamera;
    private bool isPlacing;

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (!isPlacing)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            isPlacing = false;
            return;
        }
        
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            PlaceWorkers();
        }   
    }

    public void BuyWorkers()
    {
        if (isPlacing)
        {
            return;
        }

        if (goldWallet.CurrentGold < workersCost)
        {
            Debug.Log("Not enough gold!");
            return;
        }

        isPlacing = true;
    }

    private void PlaceWorkers()
    {
        if (!goldWallet.TrySpend(workersCost))
        {
            isPlacing = false;
            return;
        }

        Vector3 position =  mainCamera.ScreenToWorldPoint(Input.mousePosition);
        position.z = 0f;

        GameObject group = Instantiate(workerPrefab, position, Quaternion.identity);

        WorkerGroup workerGroup = group.GetComponentInChildren<WorkerGroup>();
        workerGroup.Initialize(goldWallet);

        isPlacing = false;
    }
}
