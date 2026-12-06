using UnityEngine;

// Ranged enemy: keeps its distance from the player and fires slow bullets at her.
// Before each shot it swells up for a moment, so the player can see it coming and dodge.

public class EnemyShooter : Enemy
{
    public EnemyBullet bulletPrefab;

    public float speed = 2f;
    public float turnSpeed = 360f;
    public float detectRange = 18f;
    public float preferredDistance = 7f; // tries to stay this far away
    public float fireInterval = 2f; // seconds between shots
    public float windUpTime = 0.5f;
    public int damage = 30;
    public float bulletSpeed = 7f;
    public int bulletsPerShot = 1; // more than 1 = a fan of bullets ("spread shooter")

    public float spreadAngle = 50f; // width of the fan in degrees
    public float shootHeight = 1f;

    private float cooldown;
    private float windUpTimer = -1f; // < 0 = not winding up
    private Vector3 normalScale;

    protected override void Awake()
    {
        base.Awake(); // health, agent and player are set up in Enemy

        normalScale = transform.localScale;
        cooldown = Random.Range(0.5f, fireInterval); // so a group doesn't fire all at once
    }

    void Update()
    {
        // 1. No player? Stand still and do nothing
        if (player == null)
        {
            Stop();
            CancelWindUp();
            return;
        }

        // 2. How far is the player? (flat on the ground)
        Vector3 toPlayer = player.position-transform.position;
        toPlayer.y = 0f;
        float distance = toPlayer.magnitude;

        // 3. Too far to see her? Stand still.
        if (distance > detectRange)
        {
            Stop();
            return;
        }

        // 4. Always look at the player (also while winding up, so we aim where she is NOW)
        TurnTowards(player.position, turnSpeed);

        // 5. Winding up? Stand still and continue the wind-up.
        if (windUpTimer >= 0f)
        {
            Stop();
            WindUp();
            return;
        }

        // 6. Keep the distance: back off when too close, step in when too far, otherwise hold still.
        Vector3 direction = toPlayer / distance;
        if (distance < preferredDistance - 1f) MoveTo(transform.position - direction * 2f, speed);
        else if (distance > preferredDistance + 1f) MoveTo(player.position, speed);
        else Stop();

        // 7. Count down to the next shot
        cooldown -= Time.deltaTime;
        if (cooldown <= 0f) windUpTimer = windUpTime;
    }

    void WindUp()
    {
        windUpTimer -= Time.deltaTime;

        // Swell up a little so the player can see the shot coming
        float progress = 1f - windUpTimer / windUpTime;
        transform.localScale = normalScale * (1f + 0.2f * progress);

        if (windUpTimer > 0f) return;

        Shoot();
        CancelWindUp();
        cooldown = fireInterval;
    }

    void CancelWindUp()
    {
        windUpTimer = -1f;
        transform.localScale = normalScale;
    }

    void Shoot()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;
        direction.Normalize();

        for (int i = 0; i < bulletsPerShot; i++)
        {
            // Spread the bullets evenly across the fan. With 3 bullets and 50°: -25°, 0°, +25°.
            float angle = 0f;
            if (bulletsPerShot > 1) angle = Mathf.Lerp(-spreadAngle / 2f, spreadAngle / 2f, i / (bulletsPerShot -1f));
            SpawnBullet(Quaternion.Euler(0f, angle, 0f) * direction);
        }
    }

    void SpawnBullet(Vector3 direction)
    {
        Vector3 spawnPosition = new Vector3(transform.position.x, shootHeight, transform.position.z) + direction * 0.7f;
        EnemyBullet.Spawn(bulletPrefab, spawnPosition, direction, bulletSpeed, damage);
    }

    void OnDrawGizmosSelected(){
        Gizmos.color = new Color(0.7f, 0.45f, 1f);
        Gizmos.DrawWireSphere(transform.position, preferredDistance);
    }

}