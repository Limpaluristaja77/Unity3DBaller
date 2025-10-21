using UnityEngine;
using TMPro;

public class StonePickup : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI messageUI;
    [SerializeField] private string message = "You found your pet rock!";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ShowMessage();
            Destroy(gameObject);
        }
    }

    private void ShowMessage()
    {
        if (messageUI != null)
        {
            messageUI.text = message;
            messageUI.gameObject.SetActive(true);
            CancelInvoke(nameof(HideMessage));
            Invoke(nameof(HideMessage), 3f); 
        }
    }

    private void HideMessage()
    {
        if (messageUI != null)
            messageUI.gameObject.SetActive(false);
    }
}
