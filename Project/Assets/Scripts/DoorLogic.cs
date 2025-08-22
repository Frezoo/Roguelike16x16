using UnityEngine;

public class DoorController : MonoBehaviour
{
    [SerializeField] private float triggerDistance;
    [SerializeField] private LayerMask characterLayer;
    [SerializeField] private Sprite openedDoor;
    [SerializeField] private Sprite closedDoor;
    [SerializeField] private AudioClip openClip;
    [SerializeField] private AudioClip closeClip;

    private SpriteRenderer doorSR;
    private AudioSource source;
    private BoxCollider2D boxCollider;

    private bool isDoorOpen = false; // Текущее состояние двери
    private bool wasPlayed = false;  // Чтобы избежать повторного проигрывания

    private void Start()
    {
        doorSR = GetComponent<SpriteRenderer>();
        source = GetComponent<AudioSource>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    private void Update()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, triggerDistance, characterLayer);

        bool shouldOpen = false;

        if (hits.Length > 0)
        {
            Character character = hits[0].gameObject.GetComponent<Character>();
            if (character != null)
            {
                shouldOpen = character.doorCanBeOpen;
            }
        }

        if (shouldOpen != isDoorOpen)
        {
            isDoorOpen = shouldOpen;

            if (isDoorOpen)
            {
                doorSR.sprite = openedDoor;
                source.PlayOneShot(openClip);
                transform.localScale = new Vector3(1, -1, 1);
                boxCollider.enabled = false;
            }
            else
            {
                doorSR.sprite = closedDoor;
                source.PlayOneShot(closeClip);
                transform.localScale = new Vector3(1, 1, 1);
                boxCollider.enabled = true;
            }
        }
    }
}