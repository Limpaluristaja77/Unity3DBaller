using UnityEngine;
using TMPro;  

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance { get; private set; }

    [SerializeField] private TextMeshProUGUI coinText; 
    private int totalCoins = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        UpdateUI();
    }

    public void AddCoins(int amount)
    {
        totalCoins += amount;
        UpdateUI();
    }

    public void SpendCoins(int amount)
    {
        totalCoins = Mathf.Max(0, totalCoins - amount);
        UpdateUI();
    }

    public int GetCoinCount() => totalCoins;

    private void UpdateUI()
    {
        if (coinText != null)
            coinText.text = "Coins: " + totalCoins;
    }
}
