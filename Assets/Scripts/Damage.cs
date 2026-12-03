
using UnityEngine;

public class Damage : MonoBehaviour
{
    [Header("Accumulated Damage")]
    [Tooltip("Starts at 0% each stock. Higher damage increases knockback; it never causes a KO by itself.")]
    [SerializeField, Min(0f)] private float damagePercent = 0f;

    [Header("Player Settings")]
    public int playerNumber = 1;
    public Transform respawnPoint;

    private bool defeated = false;
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        damagePercent = 0f;
    }

    public void InitializeForMatch(int slot, Transform spawnPoint)
    {
        playerNumber = slot;
        respawnPoint = spawnPoint;
    }

    public void TakeDamage(int damage)
    {
        if (defeated || damage <= 0)
            return;

        // Damage accumulates past 100%. Only a death zone can cost a stock.
        damagePercent += damage;

        Debug.Log(
            gameObject.name + " took " + damage + " damage. Total: " + damagePercent + "%."
        );
    }

    // Called by DeathZone when a player leaves the playable area.
    public void LoseStock()
    {
        if (defeated)
            return;

        defeated = true;

        if (MatchManager.Instance != null)
        {
            MatchManager.Instance.PlayerLostStock(playerNumber);
        }
        else
        {
            Debug.LogWarning("No MatchManager found.");
        }
    }

    public void RespawnPlayer()
    {
        if (defeated == false)
            return;

        // Clear combat hit stun
        GetComponentInParent<Combat>()?.ClearHitStun();

        // Stop player movement
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        // Return to individual spawn point
        if (respawnPoint != null)
        {
            transform.position = respawnPoint.position;
        }
        else
        {
            Debug.LogWarning(
                gameObject.name + " has no respawn point assigned."
            );
        }

        // Every new stock starts at 0% damage.
        damagePercent = 0f;

        // Allow player to fight again
        defeated = false;
    }

    public float GetDamagePercent()
    {
        return damagePercent;
    }

    public bool IsDefeated()
    {
        return defeated;
    }
}
