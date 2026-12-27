using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public bool canControl;
    
    [SerializeField] private float speed;
    [SerializeField] private float jumpHeight;

    private const float gravity = -9.81f;
    private CharacterController characterController;
    private InputActions inputActions;
    private Vector2 moveInput;
    private float verticalVelocity;

    private void OnEnable()
    {
        if (inputActions == null)
            inputActions = new InputActions();

        inputActions.Player.Enable();
    }

    private void OnDisable()
    {
        inputActions.Player.Disable();
    }

    private void OnDestroy()
    {
        inputActions?.Dispose();
    }

    private void Awake()
    {
        inputActions = new InputActions();
        characterController = gameObject.GetComponent<CharacterController>();
    }

    private void Update()
    {
        if (canControl)
            Input();
    }

    private void Input()
    {
        Move();
        if (characterController.isGrounded && inputActions.Player.Jump.IsPressed())
        {
            Jump();
        }
    }

    private void Move()
    {
        if (characterController.isGrounded)
        {
            moveInput = inputActions.Player.Move.ReadValue<Vector2>();
        }

        Vector3 move = Vector3.ClampMagnitude(transform.right * moveInput.x + transform.forward * moveInput.y, 1f);
            
        if (characterController.isGrounded && verticalVelocity < 0)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 finalVelocity = (move * speed) + (Vector3.up * verticalVelocity);

        characterController.Move(finalVelocity * Time.deltaTime);
    }

    private void Jump()
    {
        verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
    }
}
