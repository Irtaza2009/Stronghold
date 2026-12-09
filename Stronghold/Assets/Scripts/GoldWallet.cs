using UnityEngine;
using TMPro;

public class GoldWallet : MonoBehaviour
{
    [SerializeField] private int startingGold = 25;

    [SerializeField] private TMP_Text goldText;

    public int CurrentGold { get; private set; }

    private void Awake()
    {
        CurrentGold = startingGold;
        UpdateGoldText();
    }

    public void AddGold(int amount)
    {
        CurrentGold += amount;
        UpdateGoldText();
        Debug.Log($"Current gold: {CurrentGold}");
    }

    public bool TrySpend(int amount)
    {
        if (CurrentGold < amount)
        {
            return false;
        }

        CurrentGold -= amount;
        UpdateGoldText();
        return true;
    }

    private void UpdateGoldText()
    {
        if (goldText != null)
        {
            goldText.text = $"Gold: {CurrentGold}";
        }
    }
}
