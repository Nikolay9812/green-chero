using UnityEngine;

// The exit door of a room: it sinks into the flor when it opens, and a glow appears in the doorway.
// Room will call Open() when all enemies are dead.
// For now you can open it by hand: in Play mode click the : on the Door component and chose "Open".
public class Door : MonoBehaviour
{
    public float moveSpeed = 3f; // meters per second
    public GameObject glow; // the shiny thing in the doorway, hidden until the door opens

    public bool IsOpen { get; private set; }

    private float closedY; // where it stands when closed (where you placed it)
    private float openY; // fully under he floor

    void Awake()
    {
        closedY = transform.position.y;

        // Sink by the door's own height, so it ends up fully under he floor
        float height = GetComponent<Renderer>().bounds.size.y;
        openY = closedY - height - 0.1f;

        if (glow != null) glow.SetActive(false);
    }

    [ContextMenu("Open")]
    public void Open()
    {
        if (IsOpen) return;
        IsOpen = true;

        SetBlocking(false);

        if (glow != null) glow.SetActive(true);
    }

    void Update()
    {
        if (!IsOpen) return;

        float targetY = IsOpen ? openY : closedY;
        SetY(Mathf.MoveTowards(transform.position.y, targetY, moveSpeed * Time.deltaTime));

        // Fully down: hide it (it can't be seen under the floor anyway)
        if (transform.position.y <= openY) gameObject.SetActive(false);

    }

    void SetBlocking(bool blocking)
    {
        foreach (Collider col in GetComponentsInChildren<Collider>()) col.enabled = blocking;
    }

    void SetY(float y)
    {
        Vector3 position = transform.position;
        position.y = y;
        transform.position = position;
    }
}
