using UnityEngine;
using TMPro;

public class PlayerScript : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 1.0f;
    [SerializeField] private float maxSpeed = 3.0f;
    [SerializeField] private float bounceForceMultiplier = 5.0f;

    [Header("Super Jump")]
    [SerializeField] private float superJumpForceMultiplier = 10.0f;
    [SerializeField] private float superJumpChargeTime = 2.0f;

    [Header("Scoring")]
    [SerializeField] private float reboundBounciness = 0.965f;

    [Header("Component References")]
    [SerializeField] private TextMeshProUGUI chargeLabel;
    [SerializeField] private PhysicsMaterial hoopBounceMaterial;

    // Components (Self)
    private Vector2 movement;
    private InputSystem_Actions input;
    private Animator animator;
    private Rigidbody rigidbody;

    // Components (External)
    private Camera mainCamera;

    // Private Variables
    private float charge;
    private float chargeTimer;
    private bool superJumpOnNextFixedUpdate;

    // Private Readonly Variables
    private readonly int xHash = Animator.StringToHash("X");
    private readonly int yHash = Animator.StringToHash("Y");

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        rigidbody = GetComponent<Rigidbody>();

        mainCamera = GetComponentInChildren<Camera>();

        input = new InputSystem_Actions();

        hoopBounceMaterial.bounciness = reboundBounciness;
    }

    void Update()
    {
        HandleAnimation();
        HandleSuperJump();
    }

    void FixedUpdate()
    {
        if (movement != Vector2.zero)
        {
            Vector3 force = speed * mainCamera.transform.TransformVector(movement);
            rigidbody.AddForce(force, ForceMode.Impulse);

            // Scales x and z of linearVelocity by .99f if velocity exceeds maxSpeed
            if (rigidbody.linearVelocity.sqrMagnitude > maxSpeed * maxSpeed)
            {
                rigidbody.linearVelocity = Vector3.Scale(rigidbody.linearVelocity, new Vector3(.99f, 1, .99f));
            }
        }

        if (superJumpOnNextFixedUpdate)
        {
            rigidbody.AddForce(superJumpForceMultiplier * Vector3.up, ForceMode.VelocityChange);
            superJumpOnNextFixedUpdate = false;
        }
    }

    public void HandleAnimation()
    {
        movement = input.Player.Move.ReadValue<Vector2>();

        animator.SetFloat(xHash, movement.x);
        animator.SetFloat(yHash, movement.y);
    }

    public void HandleSuperJump()
    {
        if (input.Player.Jump.IsPressed())
        {
            if (charge < 1.0f)
            {
                chargeTimer += Time.deltaTime;
            }
        }
        else
        {
            // Super Jump!
            if (charge >= 1.0f)
            {
                chargeTimer = 0.0f;
                superJumpOnNextFixedUpdate = true;
            }
            // Timer goes down
            else if (charge > 0.0f)
            {
                chargeTimer -= Time.deltaTime * 2;
            }
        }

        charge = Mathf.Clamp01(chargeTimer / superJumpChargeTime);
        chargeLabel.text = "Charge: " + Mathf.Round(charge * 100);
    }

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Floor"))
        {
            rigidbody.AddForce(bounceForceMultiplier * Vector3.up, ForceMode.VelocityChange);
        }
        //else if (collision.gameObject.CompareTag("Hoop"))
        //{
        //    rigidbody.AddForce(-reboundForceMultiplier * rigidbody.linearVelocity.normalized, ForceMode.VelocityChange);
        //}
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
