using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Enemy : MonoBehaviour
{
    public int maxHealth = 100;

    // Every living enemy in the scene. The player's auto-shoot looks here for the nearest target,
    // so we don't need tags or FindObjectsByType every frame.
    public static readonly List<Enemy> All = new List<Enemy>();

    public int CurrentHealth { get; private set; }
    public bool IsDead => CurrentHealth <= 0;
    protected NavMeshAgent agent;

    protected Transform player;
    protected PlayerHealth playerHealth;

    protected virtual void Awake()
    {
        CurrentHealth = maxHealth;

        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.acceleration = 40f;

        GameObject playerObject = GameObject.FindWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
            playerHealth = player.GetComponent<PlayerHealth>();
        }
        else Debug.LogWarning("Enemy: no object with the tag 'Player' in the scene!");
    }

    // Walks towards a point, going around walls on the way. Used by all EnemyTypes.
    // The agent also steers around other enemies, so a group doesn't melt into one blob.
    public void MoveTo(Vector3 destination, float speed)
    {
        if (!agent.isOnNavMesh) return;

        agent.speed = speed;
        agent.isStopped = false;
        agent.SetDestination(destination);
    }

    // Stands still (for example while winding up an attack)
    public void Stop()
    {
        if (agent.isOnNavMesh) agent.isStopped = true;
    }

    // Turns to face a point on the ground (no tilting)
    public void TurnTowards(Vector3 point, float turnSpeed)
    {
        Vector3 toPoint = point - transform.position;
        toPoint.y = 0f;
        if (toPoint.sqrMagnitude < 0.001f) return;

        Quaternion targetRotation = Quaternion.LookRotation(toPoint);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
    }

    void OnEnable()
    {
        All.Add(this);
    }

    void OnDisable()
    {
        All.Remove(this);
    }

    public void TakeDamage(int amount)
    {
        if (IsDead) return;

        CurrentHealth -= amount;

        if (IsDead) Die();
    }

    void Die()
    {
        Destroy(gameObject);
    }
}
