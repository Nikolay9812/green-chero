using System;
using UnityEngine;

// The way out of a room: an invisible trigger in the doorway, behind the door.
[RequireComponent(typeof(BoxCollider))]
public class RoomExit : MonoBehaviour
{
    // ChapterMeneger listens to this
    public static event Action Reached;

    private bool reached; // so it can't fire twice

    void OnTriggerEnter(Collider other)
    {
        if (reached) return;

        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        if (player == null || player.IsDead) return;

        reached = true;
        Reached?.Invoke();
    }
}
