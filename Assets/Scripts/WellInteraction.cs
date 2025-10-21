using UnityEngine;
using TMPro;

public class WellInteraction : MonoBehaviour
{
    [SerializeField] private int requiredCoins = 5;
    [SerializeField] private TextMeshProUGUI messageUI;
    [SerializeField] private GameObject pathToClear;

    private bool used = false;

    private void OnTriggerEnter(Collider other)
    {
        if (used) return;
        if (!other.CompareTag("Player")) return;

        int coins = CoinManager.Instance.GetCoinCount();

        if (coins >= requiredCoins)
        {
            CoinManager.Instance.SpendCoins(requiredCoins);
            used = true;

            if (pathToClear != null)
            {
                pathToClear.SetActive(false);

            }
        }
        else
        {
            int missing = requiredCoins - coins;
            ShowMessage($"You need atleast {missing} coin");
        }
    }

    private void ShowMessage(string msg)
    {
        if (messageUI == null) return;
        messageUI.text = msg;
        messageUI.gameObject.SetActive(true);
        CancelInvoke(nameof(HideMessage));
        Invoke(nameof(HideMessage), 3f);
    }

    private void HideMessage()
    {
        if (messageUI != null)
            messageUI.gameObject.SetActive(false);
    }
}
