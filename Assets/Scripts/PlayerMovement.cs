using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Move Speed")]
    public float baseMoveSpeed = 5f;
    public float moveSpeed = 5f;

    [Header("Bonuses")]
    public float bonusMoveSpeedFromCards = 0f;

    private Rigidbody2D rb;
    private Vector2 movement;
    private PlayerAttributes attributes;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        attributes = GetComponent<PlayerAttributes>();
    }

    void Start()
    {
        RecalculateMoveSpeed();
    }

    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        movement = movement.normalized;

        RecalculateMoveSpeed();
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }

    public void AddMoveSpeed(float amount)
    {
        bonusMoveSpeedFromCards += amount;
        RecalculateMoveSpeed();

        Debug.Log("DIRECT MOVE SPEED CARD APPLIED | Bonus: +" + amount + " | Final Move Speed: " + moveSpeed);
    }

    public void RecalculateMoveSpeed()
    {
        float attributeMoveSpeed = 0f;

        if (attributes != null)
            attributeMoveSpeed = attributes.bonusMoveSpeed;

        moveSpeed = baseMoveSpeed + attributeMoveSpeed + bonusMoveSpeedFromCards;
    }
}