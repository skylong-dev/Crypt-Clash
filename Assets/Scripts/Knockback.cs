using UnityEngine;

public class Knockback : MonoBehaviour
{
    public float defaultKnockback = 5f;
    public float upwardForce = 2f;

    [Header("Damage Scaling")]
    [Tooltip("Extra knockback per damage point. 0.01 means 100% damage gives 2x knockback.")]
    [Min(0f)] public float knockbackGrowthPerPercent = 0.01f;

    private Rigidbody2D rb;
    private Damage damageReceiver;

    // Other scripts can temporarily disable knockback.
    private bool canBeKnockedBack = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        damageReceiver = GetComponent<Damage>();
        if (damageReceiver == null)
            damageReceiver = GetComponentInChildren<Damage>();
        if (damageReceiver == null)
            damageReceiver = GetComponentInParent<Damage>();

        if (rb == null)
        {
            Debug.LogWarning("No Rigidbody2D found on " + gameObject.name);
        }
    }

    public void ApplyKnockback(
        float horizontalForce,
        float verticalForce,
        bool attackerFacingRight)
    {
        if (rb == null)
        {
            return;
        }

        if (!canBeKnockedBack || (damageReceiver != null && damageReceiver.IsDefeated()))
        {
            return;
        }

        float direction = attackerFacingRight ? 1f : -1f;
        // Combat adds this hit's damage before calling ApplyKnockback.
        Vector2 impulse = new Vector2(horizontalForce * direction, verticalForce)
            * GetKnockbackMultiplier();

        rb.linearVelocity = Vector2.zero;
        rb.AddForce(impulse, ForceMode2D.Impulse);

        Debug.Log("Knockback applied to " + gameObject.name);
    }

    public float GetKnockbackMultiplier()
    {
        float damagePercent = damageReceiver != null ? damageReceiver.GetDamagePercent() : 0f;
        return 1f + Mathf.Max(0f, damagePercent) * Mathf.Max(0f, knockbackGrowthPerPercent);
    }

    public void ResetKnockback()
    {
        canBeKnockedBack = true;
    }

    public void DisableKnockback()
    {
        canBeKnockedBack = false;
    }
}
