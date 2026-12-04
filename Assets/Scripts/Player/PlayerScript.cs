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

    [Header("Human Interaction")]
    [SerializeField] private int minButtonMashes = 10;
    [SerializeField] private int maxButtonMashes = 50;
    [SerializeField] private float secondsInvincibilityAfterDribble = 1.0f;

    [Header("Component References")]
    [SerializeField] private TextMeshProUGUI chargeLabel;
    [SerializeField] private PhysicsMaterial hoopBounceMaterial;

    [Header("Audio")]
    [SerializeField] private AudioClip[] dribbleSFX;
    [SerializeField] private AudioClip[] shootSFX;
    [SerializeField] private AudioClip superJumpSFX;
    [SerializeField] private AudioClip rimSFX;
    [SerializeField] private AudioClip backboardSFX;
    [SerializeField] private AudioClip escapeSFX;

    [Header("Demo")]
    [SerializeField] private bool demoMode;

    // Components (Self)
    private Vector2 movement;
    private InputSystem_Actions input;
    private Animator animator;
    private Rigidbody rigidbody;
    private AudioSource audioSource;

    // Components (External)
    private Camera mainCamera;
    private Transform defaultParent;

    // Private Variables
    private Quaternion initialRotation;

    private float charge;
    private float chargeTimer;
    private bool superJumpOnNextFixedUpdate;

    private bool isBeingDribbled;
    private float dribbledIVTimer;
    private int requiredButtonMashes;
    private int buttonMashes;

    private bool shoot;
    private bool isBeingShot;
    private Vector3 thisShotVector;
    private float thisShotMultiplier;

    private bool isWaitingOnHalfCourt;

    // Private Readonly Variables
    private readonly int xHash = Animator.StringToHash("X");
    private readonly int yHash = Animator.StringToHash("Y");

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        rigidbody = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();

        mainCamera = GetComponentInChildren<Camera>();
        defaultParent = transform.parent;

        initialRotation = transform.rotation;

        input = new InputSystem_Actions();

        hoopBounceMaterial.bounciness = reboundBounciness;
    }

    void Update()
    {
        if (demoMode) return;

        HandleAnimation();
        HandleRotation();
        HandleSuperJump();

        if (isBeingDribbled)
        {
            HandleDribbleEscape();
        }
        else if (dribbledIVTimer > 0)
        {
            dribbledIVTimer -= Time.deltaTime;
        }
    }

    void FixedUpdate()
    {
        if (demoMode) return;

        if (shoot)
        {
            shoot = false;

            rigidbody.linearVelocity = Vector3.zero;
            rigidbody.AddForce(thisShotMultiplier * thisShotVector.normalized, ForceMode.VelocityChange);

            audioSource.PlayOneShot(shootSFX[Random.Range(0, shootSFX.Length)]);

            return;
        }

        if (isBeingDribbled || isBeingShot || isWaitingOnHalfCourt) return;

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
            audioSource.PlayOneShot(superJumpSFX);
            superJumpOnNextFixedUpdate = false;
        }
    }

    public void HandleAnimation()
    {
        movement = input.Player.Move.ReadValue<Vector2>();

        animator.SetFloat(xHash, movement.x);
        animator.SetFloat(yHash, movement.y);
    }

    public void HandleRotation()
    {
        transform.rotation = initialRotation;
    }

    public void HandleSuperJump()
    {
        if (!isBeingDribbled && !isBeingShot && !isWaitingOnHalfCourt
            && input.Player.Jump.IsPressed())
        {
            if (input.Player.Jump.WasPressedThisFrame() || chargeTimer == 0.0f)
            {
                audioSource.Play();
            }

            if (charge < 1.0f)
            {
                chargeTimer += Time.deltaTime;
            }
        }
        else
        {
            // Super Jump!
            if (!isBeingDribbled && charge >= 1.0f)
            {
                chargeTimer = 0.0f;
                superJumpOnNextFixedUpdate = true;
            }
            // Timer goes down
            else if (charge > 0.0f)
            {
                audioSource.Stop();
                chargeTimer -= Time.deltaTime * 2;
            }
        }

        charge = Mathf.Clamp01(chargeTimer / superJumpChargeTime);
        chargeLabel.text = "Charge: " + Mathf.Round(charge * 100);
    }

    public void HandleDribbleEscape()
    {
        if (!isBeingShot && !isWaitingOnHalfCourt && input.Player.Jump.WasPressedThisFrame())
        {
            buttonMashes++;
            audioSource.PlayOneShot(escapeSFX);

            if (buttonMashes >= requiredButtonMashes)
            {
                isBeingDribbled = false;

                dribbledIVTimer = secondsInvincibilityAfterDribble;

                transform.parent = defaultParent;
            }
        }
    }

    public void LockToEnemy(Transform enemyTransform, Transform enemyTPPoint)
    {
        if (isBeingDribbled || isBeingShot || dribbledIVTimer > 0) return;

        isBeingDribbled = true;

        transform.position = enemyTPPoint.position;
        transform.parent = enemyTransform;

        rigidbody.linearVelocity = Vector3.zero;

        requiredButtonMashes = Random.Range(minButtonMashes, maxButtonMashes + 1);
        buttonMashes = 0;
    }

    public void Shoot(Transform enemyShootTPPoint, Vector3 hoopPosition, float yDifference, float xDifference, float forceMult)
    {
        shoot = true;
        isBeingShot = true;
        isBeingDribbled = false;

        transform.position = enemyShootTPPoint.position;
        transform.parent = defaultParent;

        Vector3 force = hoopPosition - transform.position;
        force.y += yDifference;
        force.x += xDifference;

        thisShotVector = force;
        thisShotMultiplier = forceMult;
    }

    public void Scored()
    {
        isWaitingOnHalfCourt = true;
        rigidbody.linearVelocity = Vector3.Scale(rigidbody.linearVelocity, new Vector3(0.1f, 1, 0.1f));
    }

    public void HalfCourt()
    {
        Debug.Log("Made it to half court!");

        HumanAgent.PlayerScored = false;
        isWaitingOnHalfCourt = false;
    }

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Floor"))
        {
            rigidbody.AddForce(bounceForceMultiplier * Vector3.up, ForceMode.VelocityChange);
            audioSource.PlayOneShot(dribbleSFX[Random.Range(0, dribbleSFX.Length)]);

            if (isBeingShot)
            {
                isBeingShot = false;
                HumanAgent.WatchingBall = false;
            }
        }
        else if (collision.gameObject.CompareTag("Hoop"))
        {
            audioSource.PlayOneShot(rimSFX);
        }
        else if (collision.gameObject.CompareTag("Backboard"))
        {
            audioSource.PlayOneShot(backboardSFX);
        }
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
