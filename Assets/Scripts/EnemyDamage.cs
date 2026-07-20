using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public int damage = 10;
    public float damageCooldown = 1f;

    private float lastDamageTime;

    void Start()
    {
        if (EnemyScalingManager.Instance != null)
        {
            damage = Mathf.RoundToInt(
                damage * EnemyScalingManager.Instance.GetDamageMultiplier()
            );
        }

        Debug.Log(
            gameObject.name +
            " Damage Scaled To: " +
            damage
        );
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        if (Time.time < lastDamageTime + damageCooldown)
            return;

        PlayerHealth playerHealth =
            collision.gameObject.GetComponent<PlayerHealth>();

        if (playerHealth == null)
            return;

        playerHealth.TakeDamage(damage);

        lastDamageTime = Time.time;
    }
}