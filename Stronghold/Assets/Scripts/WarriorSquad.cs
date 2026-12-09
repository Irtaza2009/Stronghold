using UnityEngine;
using UnityEngine.EventSystems;

public class WarriorSquad : MonoBehaviour
{
    [Header("Formation")]
    [SerializeField] private GameObject swordsmanPrefab;
    [SerializeField] private int soldierCount = 6;
    [SerializeField] private float spacing = 0.5f;

    [Header("Purchasing")]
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
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            isPlacing = false;
            Debug.Log("Squad placement canceled!");
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }
            PlaceSquad();
        }
    }

    public void BuyWarriors()
    {
        if (isPlacing)
        {
            return;
        }

        if (goldWallet.CurrentGold < squadCost)
        {
            Debug.Log("Not enough gold!");
            return;
        }

        isPlacing = true;
        Debug.Log("Click on the ground to place the warrior squad.");
    }

    private void PlaceSquad()
    {
        if (!goldWallet.TrySpend(squadCost))
        {
            Debug.Log("Not enough gold to place the squad.");
            isPlacing = false;
            return;
        }

        Vector3 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0f;

        SpawnSquad(mousePosition);
        isPlacing = false;

        Debug.Log("Warrior squad placed!");
    }

    public void SpawnSquad(Vector3 position)
    {
        int soldierIndex = 0;

        for (int row = 0; row < 3; row++)
        {
            int soldierInRow = row + 1;

            for (int column = 0; column < soldierInRow; column++)
            {
                if (soldierIndex >= soldierCount)
                {
                    return;
                }

                float x = (column - (soldierInRow - 1) / 2f) * spacing;
                float y = -row * spacing;

                Vector3 spawnPosition = position + new Vector3(x, y, 0f);

                Instantiate(swordsmanPrefab, spawnPosition, Quaternion.identity, transform);
                soldierIndex++;
            }
        }
    }
}
