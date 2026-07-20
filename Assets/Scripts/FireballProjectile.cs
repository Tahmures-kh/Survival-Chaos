using UnityEngine;

public class FireballProjectile : MonoBehaviour
{
    public float speed = 6f;
    public float lifeTime = 3f;

    private Vector2 direction;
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
        direction = newDirection.normalized;
        damage = newDamage;
        weaponName = newWeaponName;
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                Vector2 knockbackDirection = other.transform.position - transform.position;

                enemyHealth.TakeDamage(damage, knockbackDirection, 2f);

                if (damageTracker != null)
                {
                    damageTracker.AddDamage(weaponName, damage);
                }
            }

            Destroy(gameObject);
        }
    }
}