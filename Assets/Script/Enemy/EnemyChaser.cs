using UnityEngine;

public class EnemyChaser : Enemy
{
    public float speed = 3f;
    public float turnSpeed = 540f;
    public float detectRange = 20f;
    public float attackRange = 1.3f;
    public int damage = 40;
    public float windUpTime = 0.35f;
    public float attackCooldown = 1f;
    private float cooldown;
    private float windUpTimer = -1f;
    private Vector3 normalScale;

    protected override void Awake()
    {
        base.Awake();

        normalScale = transform.localScale;
    }

    void Update()
    {
        cooldown -= Time.deltaTime;

        if (player == null)
        {
            Stop();
            CancelWindUp();
            return;
        }

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        float distance = toPlayer.magnitude;

        if (windUpTimer >= 0f)
        {
            Stop();
            WindUp(distance);
            return;
        }

        if (distance > detectRange)
        {
            Stop();
            return;
        }

        TurnTowards(player.position, turnSpeed);

        if (distance > attackRange)
        {
            // The NavMesh finds the way, even if a wall is in between
            MoveTo(player.position, speed);
            return;
        }

        Stop();
        if (cooldown <= 0f) windUpTimer = windUpTime;
    }

    void WindUp(float distance)
    {
        windUpTimer -= Time.deltaTime;

        // Swell up a little so the player can see the hit coming
        float progress = 1f - windUpTimer / windUpTime;
        transform.localScale = normalScale * (1f + 0.25f * progress);

        if (windUpTimer > 0f) return;

        // The hit only lands if the player is still close (a bit of extra reach feels fair)
        if (distance <= attackRange + 0.4f) Debug.Log("Chaser hit the player for " + damage);

        CancelWindUp();
        cooldown = attackCooldown;
    }

    void CancelWindUp()
    {
        windUpTimer = -1f;
        transform.localScale = normalScale;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}