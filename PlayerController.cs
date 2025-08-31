using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float runMultiplier = 1.5f;
    public float jumpForce = 6f;
    public float gravity = -20f;
    public Transform cameraPivot;
    public int coins = 0;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;

    public Shield shield;
    public Tool tool;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0) velocity.y = -2f;

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 forward = Vector3.Scale(Camera.main.transform.forward, new Vector3(1,0,1)).normalized;
        Vector3 right = Camera.main.transform.right;
        Vector3 move = (forward * v + right * h).normalized;

        float speed = moveSpeed * (Input.GetKey(KeyCode.LeftShift) ? runMultiplier : 1f);
        controller.Move(move * speed * Time.deltaTime);

        if (Input.GetButtonDown("Jump") && isGrounded)
            velocity.y = jumpForce;

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.Q)) shield?.Activate();
        if (Input.GetKeyDown(KeyCode.E)) tool?.Use();
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        UIManager.Instance?.SetCoins(coins);
    }

    public bool SpendCoins(int amount)
    {
        if (coins < amount) return false;
        coins -= amount;
        UIManager.Instance?.SetCoins(coins);
        return true;
    }
}
