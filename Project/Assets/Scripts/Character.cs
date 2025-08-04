using UnityEngine;

enum Direction
{
    Idle,
    Up,
    Left,
    Right,
    Down
}

public class Character : MonoBehaviour
{
    [Header("Components")]
    private Rigidbody2D characterRB;
    [SerializeField] private Animator characterAnimator;

    [Header("Movement")]
    private int HorizontalAxis;
    private int VerticalAxis;
    private Vector2 MovementVector;
    public float Speed;
    private Direction characterDirection = Direction.Idle;

    [Header("Attack")]
    private bool isAttack;


    void Start()
    {
        characterRB = GetComponent<Rigidbody2D>();
    }


    void Update()
    {
        Movement();
        Attack();
        SetDirection();

        characterAnimator.SetBool("Right", characterDirection == Direction.Right);
        characterAnimator.SetBool("Left", characterDirection == Direction.Left);
        characterAnimator.SetBool("Up", characterDirection == Direction.Up);
        characterAnimator.SetBool("Down", characterDirection == Direction.Down);

    }

    private void SetDirection()
    {
        if (HorizontalAxis == 1 || (HorizontalAxis == 1 && VerticalAxis == 1) || (HorizontalAxis == 1 && VerticalAxis == -1))
            characterDirection = Direction.Right;
        else if (HorizontalAxis == -1 || (HorizontalAxis == -1 && VerticalAxis == 1) || (HorizontalAxis == -1 && VerticalAxis == -1))
            characterDirection = Direction.Left;
        else if (VerticalAxis == -1)
            characterDirection = Direction.Down;
        else if (VerticalAxis == 1)
            characterDirection = Direction.Up;
        else
            characterDirection = Direction.Idle;
    }

    private void Attack()
    {
        if (Input.GetMouseButtonDown(0))
        {
            isAttack = true;
        }
    }

    private void Movement()
    {
        HorizontalAxis = (int)Input.GetAxisRaw("Horizontal");
        VerticalAxis = (int)Input.GetAxisRaw("Vertical");
        MovementVector = new Vector2(HorizontalAxis * Speed, VerticalAxis * Speed);
        MovementVector = Vector2.ClampMagnitude(MovementVector, Speed);
        characterRB.linearVelocity = MovementVector;
    }
}
