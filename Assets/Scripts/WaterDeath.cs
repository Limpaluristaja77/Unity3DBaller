using UnityEngine;
using UnityEngine.UI;

public class WaterDeath : MonoBehaviour
{
    [SerializeField] private GameObject deathMessageUI;
    [SerializeField] private float respawnDelay = 3f;      // time before respawn
    [SerializeField] private float messageHideDelay = 4f;  // time before hiding message
    [SerializeField] private Transform respawnPoint;
    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Water"))
        {
            ShowDeathMessage();
        }
    }

    private void ShowDeathMessage()
    {
        if (deathMessageUI == null)
        {
            return;
        }

        deathMessageUI.SetActive(true);

        Invoke(nameof(RespawnPlayer), respawnDelay);
        Invoke(nameof(HideMessage), messageHideDelay);
    }

    private void RespawnPlayer()
    {
        if (respawnPoint == null)
        {
            return;
        }

        transform.position = respawnPoint.position;
        transform.rotation = respawnPoint.rotation;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

    }

    private void HideMessage()
    {
        if (deathMessageUI != null)
            deathMessageUI.SetActive(false);
    }
}
