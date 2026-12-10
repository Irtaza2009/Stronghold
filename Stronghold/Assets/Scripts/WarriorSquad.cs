using UnityEngine;
using UnityEngine.EventSystems;

public class WarriorSquad : MonoBehaviour
{
    [Header("Purchasing")]
    [SerializeField] private GameObject squadPrefab;
    [SerializeField] private int squadCost = 50;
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
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            isPlacing = false;
            Debug.Log("Squad placement cancelled.");
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject())
                return;

            PlaceSquad();
        }
    }

    public void BuyWarriors()
    {
        if (isPlacing)
            return;

        if (goldWallet.CurrentGold < squadCost)
        {
            Debug.Log("Not enough gold!");
            return;
        }

        isPlacing = true;
        Debug.Log("Click somewhere on the battlefield to deploy your squad.");
    }

    private void PlaceSquad()
    {
        if (!goldWallet.TrySpend(squadCost))
        {
            isPlacing = false;
            return;
        }

        Vector3 position = mainCamera.ScreenToWorldPoint(
            Input.mousePosition
        );

        position.z = 0f;

        GameObject squad = Instantiate(
            squadPrefab,
            position,
            Quaternion.identity
        );

        squad.GetComponent<SquadPatrol>().Initialize();

        isPlacing = false;

        Debug.Log("Warrior squad deployed!");
    }
}
