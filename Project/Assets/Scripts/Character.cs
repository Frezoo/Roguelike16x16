using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

enum Direction
{
    Idle,
    Up,
    Left,
    Right,
    Down
}

enum AttackDirection
{

    Down,
    Up,
    Left,
    Right,
    None
}

public class Character : MonoBehaviour
{
    [Header("Components")]
    private Rigidbody2D characterRB;
    [SerializeField] private Animator characterAnimator;
    [SerializeField] private Transform characterTransform;
    private CameraShake cameraShakeScript;
    [SerializeField] private CharacterSound sound;

    [Header("Movement")]
    private int HorizontalAxis;
    private int VerticalAxis;
    private Vector2 MovementVector;
    public float Speed;
    private Direction characterDirection = Direction.Idle;

    [Header("Attack")]
    private bool isAttack;
    const float animationSpeedModificator = 1.7f;
    [SerializeField] private float attackRadius = 0.5f;    
    [SerializeField] private LayerMask enemyLayer;         
    [SerializeField] private int damage = 1;
    [SerializeField] private Vector3[] deltaAttackDirection;
    [SerializeField] private AttackDirection attackDirection = AttackDirection.None;

    [SerializeField] private int health;

    [Header("Debug")]
    [SerializeField] private bool showGizmos = true;       
    [SerializeField] private Color gizmoColor = Color.red;

    [Header("Other")]
    public bool doorCanBeOpen;

    void Start()
    {
        characterRB = GetComponent<Rigidbody2D>();
        characterTransform = transform;
        cameraShakeScript = GameObject.Find("CinemachineCamera").GetComponent<CameraShake>();
    }


    void Update()
    {
        Movement();
        Attack();
        SetDirection();

        if (!isAttack)
        {
            characterAnimator.SetBool("Right", characterDirection == Direction.Right);
            characterAnimator.SetBool("Left", characterDirection == Direction.Left);
            characterAnimator.SetBool("Up", characterDirection == Direction.Up);
            characterAnimator.SetBool("Down", characterDirection == Direction.Down);
        }
        else
        {
            characterAnimator.SetBool("Right", false);
            characterAnimator.SetBool("Left", false);
            characterAnimator.SetBool("Up", false);
            characterAnimator.SetBool("Down", false);
        }
        

    }

    private void SetDirection()
    {
        if (HorizontalAxis > 0)
            characterDirection = Direction.Right;
        else if (HorizontalAxis < 0)
            characterDirection = Direction.Left;
        else if (VerticalAxis > 0)
            characterDirection = Direction.Up;
        else if (VerticalAxis < 0)
            characterDirection = Direction.Down;
        else
            characterDirection = Direction.Idle;
    }

    public void GetDamage(int damage)
    {
        health -= damage;
        sound.PlayDamageSound();
    }

    private void Attack()
    {
        if (Input.GetMouseButtonDown(0) && !isAttack)
        {
            Vector3 MousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector3 delta = characterTransform.position - MousePosition;
            sound.PlayAttackSound();

            if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
            {
                if (delta.x > 0)
                {
                    StartCoroutine(AttackAnimationHandler("Attack-Left"));
                    attackDirection = (AttackDirection)2;
                }
                else
                {
                    StartCoroutine(AttackAnimationHandler("Attack-Right"));
                    attackDirection = (AttackDirection)3;
                }
            }
            else
            {
                if (delta.y < 0)
                {
                    StartCoroutine(AttackAnimationHandler("Attack-Up"));
                    attackDirection = (AttackDirection)1;
                }
                else
                {
                    StartCoroutine(AttackAnimationHandler("Attack-Down"));
                    attackDirection = (AttackDirection)0;
                }
            }
            PerformAttack();
        }
            
    }

    private IEnumerator AttackAnimationHandler(string animationName)
    {
        characterAnimator.SetBool(animationName, true);
        

        StartCoroutine(cameraShakeScript.ShakeCamera(0.2f));
        isAttack = true;

        yield return new WaitForSeconds(characterAnimator.GetCurrentAnimatorStateInfo(0).length / animationSpeedModificator);

        isAttack = false;
        attackDirection = (AttackDirection)4;
        characterAnimator.SetBool(animationName, false);
   


    }

    private void Movement()
    {
        HorizontalAxis = (int)Input.GetAxisRaw("Horizontal");
        VerticalAxis = (int)Input.GetAxisRaw("Vertical");
        MovementVector = new Vector2(HorizontalAxis * Speed, VerticalAxis * Speed);
        MovementVector = Vector2.ClampMagnitude(MovementVector, Speed);
        characterRB.linearVelocity = MovementVector;
        if (HorizontalAxis != 0 || VerticalAxis != 0)
        {
            sound.PlayWalkSound();
        }

    }

    public void PerformAttack()
    {
        
        Collider2D[] hits = Physics2D.OverlapCircleAll(characterTransform.position + deltaAttackDirection[(int)attackDirection], attackRadius, enemyLayer);

        if (hits.Length > 0)
        {
            Debug.Log($"Попал по {hits.Length} врагам!");
        }
        foreach (var hit in hits)
        {
            hit.gameObject.GetComponent<Enemy>().GetDamage(damage);
        }

    }


    private void OnDrawGizmos()
    {
        if (showGizmos)
        {
            Gizmos.color = gizmoColor;
            Gizmos.DrawWireSphere(characterTransform.position + deltaAttackDirection[(int)attackDirection], attackRadius);
            Gizmos.color = new Color(gizmoColor.r, gizmoColor.g, gizmoColor.b, 0.25f);
            Gizmos.DrawSphere(characterTransform.position + deltaAttackDirection[(int)attackDirection] , attackRadius);
        }
    }


}
