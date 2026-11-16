using UnityEngine;

public class MenuPlayerIdle : MonoBehaviour
{
    public Animator animator;

    [Header("Animator Parameter Names (same as PlayerMovements)")]
    public string moveXParam = "MoveX";
    public string moveZParam = "MoveZ";
    public string groundedParam = "IsGrounded";

    [Header("Options")]
    [Tooltip("If true, the idle parameters are re-applied every frame so nothing can push the animator out of idle.")]
    public bool forceEveryFrame = true;

    [Tooltip("Makes sure the menu character cannot be pushed around by physics.")]
    public bool freezeRigidbody = true;

    void Awake()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        if (freezeRigidbody)
        {
            Rigidbody rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.isKinematic = true;
            }
        }

        ApplyIdle();
    }

    void Update()
    {
        if (forceEveryFrame)
            ApplyIdle();
    }

    void ApplyIdle()
    {
        if (animator == null) return;

        // Zero movement + grounded = the idle state in your blend tree
        animator.SetFloat(moveXParam, 0f);
        animator.SetFloat(moveZParam, 0f);
        animator.SetBool(groundedParam, true);
    }
}