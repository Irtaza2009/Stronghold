using UnityEngine;
using UnityEngine.UI;

public class CastleHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 30;

    [Header("UI")]
    [SerializeField] private Slider healthBar;

    private int currentHealth;
    public bool IsDestroyed {get; private set;}

    private void Awake()
    {
        currentHealth = maxHealth;
        
        if (healthBar != null)
        {
            healthBar.minValue = 0;
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
            healthBar.interactable = false;
        }
    }

    public void TakeDamage(int damage)
    {
        if (IsDestroyed)
        {
            return;
        }

        currentHealth = Mathf.Max(0, currentHealth - damage);

        if (healthBar != null)
        {
            healthBar.value = currentHealth;
        }

        Debug.Log($"Castle health: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            IsDestroyed = true;
            Debug.Log("Castle destroyed!");
        }
    }
}
