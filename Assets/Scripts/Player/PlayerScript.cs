using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    [SerializeField] private float speed = 1.0f;

    // Components (Self)
    private Vector2 movement;
    private InputSystem_Actions input;
    private Animator animator;
    private Rigidbody rigidbody;

    // Components (External)
    private Camera mainCamera;

    // Private Readonly Variables
    private readonly int xHash = Animator.StringToHash("X");
    private readonly int yHash = Animator.StringToHash("Y");

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        rigidbody = GetComponent<Rigidbody>();

        mainCamera = FindAnyObjectByType<Camera>();

        input = new InputSystem_Actions();
    }

    void Update()
    {
        HandleAnimation();    
    }

    void FixedUpdate()
    {
        if (movement != Vector2.zero)
        {
            rigidbody.AddForce(Time.deltaTime * speed * mainCamera.transform.TransformVector(movement), ForceMode.Impulse);
        }
    }

    public void HandleAnimation()
    {
        movement = input.Player.Move.ReadValue<Vector2>();
        //movement.x = movement.x < 0 ? Mathf.Floor(movement.x) : Mathf.Ceil(movement.x);
        //movement.y = movement.y < 0 ? Mathf.Floor(movement.y) : Mathf.Ceil(movement.y);

        animator.SetFloat(xHash, movement.x);
        animator.SetFloat(yHash, movement.y);
    }

    void OnEnable()
    {
        input.Enable();
    }

    void OnDisable()
    {
        input.Disable();
    }
}
