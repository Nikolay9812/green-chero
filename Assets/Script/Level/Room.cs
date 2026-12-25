using UnityEngine;

public class Room : MonoBehaviour
{
    public Door exitDoor;
    public Transform playerStart;

    public bool IsCleared { get; private set; }

    private Enemy[] roomEnemies;
    private bool isActive;

    void Awake()
    {
        // Every active enemy anywhere under this room belongs to it
        roomEnemies = GetComponentsInChildren<Enemy>();
        foreach (Enemy enemy in roomEnemies)
        {
            enemy.gameObject.SetActive(false);
        }
    }

    public void Activate()
    {
        if (isActive) return;
        isActive = true;

        foreach (Enemy enemy in roomEnemies)
        {
            enemy.gameObject.SetActive(true);
        }
    }

    void Update()
    {
        if (!isActive || IsCleared) return;

        foreach (Enemy enemy in roomEnemies)
        {
            if (enemy != null) return;
        }

        IsCleared = true;

        if (exitDoor != null) exitDoor.Open();
    }
}
