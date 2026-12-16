using UnityEngine;

[RequireComponent(typeof(PlayerMovement))]
public class PlayerAnimation : MonoBehaviour
{
    public Animator animator;
    public float blendTime = 0.1f;

    private PlayerMovement movement;

    void Awake()
    {
        movement = GetComponent<PlayerMovement>();

        if (animator == null) animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        animator.SetFloat("Speed", movement.MoveAmount, blendTime, Time.deltaTime);
    }
}
