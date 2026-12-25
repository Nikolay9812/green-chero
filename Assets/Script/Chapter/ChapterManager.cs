using UnityEngine;
using System;

// Plays the rooms one by one: removes the old room, spawns the next one
// and teleports the player to its start
public class ChapterManager : MonoBehaviour
{
    public Room[] rooms; // room prefabs, played from top to bottom
    public PlayerMovement player;

    public static event Action ChapterCleared;

    private Room currentRoom;
    private int roomIndex;

    void Awake()
    {
        // phones run at 30 FPS be default, ask for 60
        Application.targetFrameRate = 60;
    }

    void OnEnable()
    {
        RoomExit.Reached += OnRoomExitReached;
    }

    void OnDisable()
    {
        // stop listening
        RoomExit.Reached -= OnRoomExitReached;
    }

    void Start()
    {
        GoToRoom(0);
    }

    void OnRoomExitReached()
    {
        int nextIndex = roomIndex + 1;

        // condition: is there no room with this index?
        if (nextIndex == rooms.Length)
        {
            player.enabled = false; // stop here, there is nothing behind the last door
            ChapterCleared?.Invoke();
            return;
        }

        GoToRoom(nextIndex);
    }

    void GoToRoom(int index)
    {
        if (currentRoom != null)
        {
            currentRoom.gameObject.SetActive(false);
            Destroy(currentRoom.gameObject);
        }

        roomIndex = index;
        currentRoom = Instantiate(rooms[index], Vector3.zero, Quaternion.identity);

        // teleport the player to currentRoom.playerStart
        player.Teleport(currentRoom.playerStart.position, currentRoom.playerStart.rotation);

        CameraFollow.Instance.SnapToTarget(); // jump, don't slide

        // wake the enemies of the new room
        currentRoom.Activate();
    }
}
