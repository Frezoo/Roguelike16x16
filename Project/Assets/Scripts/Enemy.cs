using UnityEngine;
using UnityEngine.AI;


public class Enemy : MonoBehaviour
{


    [SerializeField]
    [Header("Основные параметры")]
    private int health;
    [SerializeField]
    private int damage;
    [SerializeField]
    private GameObject view;
    [SerializeField]
    private SpriteRenderer shadow;
    private Animator animator;

    public Color DeadColor;

    private bool isAlive => health > 0;


    [SerializeField]
    [Header("Поведение агрессии")]
    private float triggerDistance = 5f;
    private bool isTriggered;

    [SerializeField]
    private float maxHarassmentDistance = 10f;
    [SerializeField]
    private float timeToUnharassment = 3f;
    private float timer;


    [SerializeField]
    [Header("Навигация")]
    private NavMeshAgent agent;
    [SerializeField]
    private Transform player;


    // === Позиция и векторы ===
    [SerializeField]
    [Header("Векторы и расстояния")]
    private Vector2 enemyPosition;
    [SerializeField]
    private Vector3 deltaVector;
    private float distance;


    [SerializeField]
    [Header("Отладка (Gizmos)")]
    private bool showGizmos = true;
    [SerializeField]
    private Color triggerColor = Color.red;
    [SerializeField]
    private Color unTriggerColor = Color.yellow;

    [Header("Звуки")]
    [SerializeField] private AudioSource source;
    [SerializeField] private AudioClip damageSound;

    void Start()
    {
        player = GameObject.Find("Character").GetComponent<Transform>();
        animator = view.GetComponent<Animator>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        isTriggered = false;
    }


    void Update()
    {
        enemyPosition = transform.position;
        distance = Vector2.Distance(player.position, enemyPosition);
       



        if (isAlive)
        {
            if (distance <= triggerDistance)
            {
                agent.SetDestination(player.position - deltaVector);
                animator.SetBool("isWalk", true);
                isTriggered = true;
                timer = 0;
            }
            if (isTriggered && distance >= maxHarassmentDistance)
            {
                timer += Time.deltaTime;
                Debug.Log(timer);
                if (timer >= timeToUnharassment)
                {
                    isTriggered = false;
                    animator.SetBool("isWalk", false);
                    agent.SetDestination(enemyPosition);
                    timer = 0;
                }
            }

            if (player.position.x - enemyPosition.x >= 0)
            {
                view.GetComponent<SpriteRenderer>().flipX = false;
            }
            else
            {
                view.GetComponent<SpriteRenderer>().flipX = true;
            }

        }
        else
        {
            animator.SetBool("isDead", true);
            Debug.Log(animator.GetCurrentAnimatorStateInfo(0).normalizedTime);
            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1)
            {
                view.GetComponent<SpriteRenderer>().color = Color.Lerp(view.GetComponent<SpriteRenderer>().color, DeadColor, Time.deltaTime * 3);
                shadow.color = Color.Lerp(shadow.color, DeadColor, Time.deltaTime * 3);
            }
            if (view.GetComponent<SpriteRenderer>().color == DeadColor)
            {
                Destroy(gameObject);
            }
            
        }




    }

    private void OnDrawGizmos()
    {
        if (showGizmos)
        {
            Gizmos.color = unTriggerColor;
            Gizmos.DrawWireSphere(transform.position, maxHarassmentDistance);
            Gizmos.color = new Color(unTriggerColor.r, unTriggerColor.g, unTriggerColor.b, 0.25f);
            Gizmos.DrawSphere(transform.position, maxHarassmentDistance);

            Gizmos.color = triggerColor;
            Gizmos.DrawWireSphere(transform.position, triggerDistance);
            Gizmos.color = new Color(triggerColor.r, triggerColor.g, triggerColor.b, 0.25f);
            Gizmos.DrawSphere(transform.position, triggerDistance);
            Debug.DrawLine(enemyPosition, player.position, Color.green, 0.01f);



        }
    }

    public void GetDamage(int damage)
    {
        health -= damage;
        PlayDamageSound();
    }

    private void PlayDamageSound()
    {
        source.PlayOneShot(damageSound);
    }
}
