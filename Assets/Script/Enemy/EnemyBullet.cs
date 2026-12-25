
using UnityEngine;

// A slow enemy bullet that flies straight, hurts the player on touch and then disappears.
// EnemyShooter and EnemyBoss create these with EnemyBullet.Spawn, so you never place one in the scene yourself.
[RequireComponent(typeof(Rigidbody))]
public class EnemyBullet : MonoBehaviour
{
    public float speed = 7f;
    public int damage = 30;
    public float lifetime = 4f;

    // Creates one bullet flying in 'direction'. Any enemy can call this.
    // "static" means it belongs to the class, not to one bullet, so we can call it before any bullet exists.
    public static EnemyBullet Spawn(EnemyBullet prefab, Vector3 position, Vector3 direction, float speed, int damage)
    {
        if (prefab == null)
        {
            Debug.LogWarning("EnemyBullet.Spawn: Bullet Prefab is not set in the inspector!");
            return null;
        }
        Quaternion rotation = Quaternion.LookRotation(direction);

        EnemyBullet bullet = Instantiate(prefab, position, rotation);

        bullet.speed = speed;
        bullet.damage = damage;
        return bullet;
    }

    void Awake()
    {
        // Same tricks as the player's Arrow kinematic trigger moved by script
        Rigidbody body = GetComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;

        foreach (Collider col in GetComponentsInChildren<Collider>()) col.isTrigger = true;

        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<Wall>() != null)
        {
            Destroy(gameObject);
            return;
        }

        if (!other.CompareTag("Player")) return;

        PlayerHealth health = other.GetComponent<PlayerHealth>();
        if (health != null) health.TakeDamage(damage);

        Destroy(gameObject);
    }
}
