using UnityEngine;

public class GoldWallet : MonoBehaviour
{
    [SerializeField] private int startingGold = 25;

    public int CurrentGold { get; private set; }

    private void Awake()
    {
        CurrentGold = startingGold;
    }

    public void AddGold(int amount)
    {
        CurrentGold += amount;
        Debug.Log($"Current gold: {CurrentGold}");
    }
}
