using UnityEngine;

public class ArrowProjectile : MonoBehaviour
{
    public float speed = 9f;
    public float lifeTime = 3f;

    private int damage;
    private string weaponName;

    private DamageTracker damageTracker;

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            damageTracker = player.GetComponent<DamageTracker>();
        }

        Destroy(gameObject, lifeTime);
    }

    public void Setup(Vector2 newDirection, int newDamage, string newWeaponName)
    {
        Vector2 direction = newDirection.normalized;

        damage = newDamage;
        weaponName = newWeaponName;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                Vector2 knockbackDirection = other.transform.position - transform.position;

                enemyHealth.TakeDamage(damage, knockbackDirection, 1.5f);

                if (damageTracker != null)
                {
                    damageTracker.AddDamage(weaponName, damage);
                }
            }

            Destroy(gameObject);
        }
    }
}