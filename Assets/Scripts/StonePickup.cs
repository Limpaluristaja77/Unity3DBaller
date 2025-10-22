using UnityEngine;
using UnityEngine.UI;

public class StonePickup : MonoBehaviour
{
    [SerializeField] private GameObject winMessageUI;
    [SerializeField] private float messageHideDelay = 4f;  // time before hiding message
    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Stone"))
        {
            ShowWinMessage();
        }
    }

    private void ShowWinMessage()
    {
        if (winMessageUI == null)
        {
            return;
        }

        winMessageUI.SetActive(true);

        Invoke(nameof(HideMessage), messageHideDelay);
    }

    private void HideMessage()
    {
        if (winMessageUI != null)
            winMessageUI.SetActive(false);
    }
}
