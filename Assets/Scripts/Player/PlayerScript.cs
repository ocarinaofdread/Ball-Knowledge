using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    private Vector2 movement;
    private InputSystem_Actions input;
    private Animator animator;
    private readonly int xHash = Animator.StringToHash("X");
    private readonly int yHash = Animator.StringToHash("Y");

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        input = new InputSystem_Actions();
    }

    void Update()
    {
        HandleAnimation();    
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
