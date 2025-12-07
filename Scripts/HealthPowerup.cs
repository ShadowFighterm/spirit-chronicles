using UnityEngine;

public class HealthPowerup : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float rotationSpeed = 90f; // degrees per second

    private float currentY = 0f;

    void Update()
    {
        // Increase Y manually
        currentY += rotationSpeed * Time.deltaTime;

        // Clamp Y to 0–360 so it doesn’t drift
        if (currentY >= 360f) currentY -= 360f;

        // Force rotation only on Y
        transform.rotation = Quaternion.Euler(0f, currentY, 0f);
    }


    void OnTriggerEnter(Collider other)
    {
        // Check if the player entered the trigger
        if (other.CompareTag("Player"))
        {
            // Call GameManager to increase life
            bool isUpdated = GameManager.Instance.IncreaseLife(1);

            // Destroy the powerup after pickup
            if (isUpdated) Destroy(gameObject);
        }
    }
}