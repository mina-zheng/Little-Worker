using UnityEngine;
using UnityEngine.InputSystem;

public class bubbleSpawner : MonoBehaviour
{
    public GameObject bubblePrefab;
    public Vector3 offset = new Vector3(0f, 1f, 0f);

    private GameObject currentBubble;
    public Transform player;
    private Collider2D objectCollider;

    public npcDialogue dialogue;

    public float interactRange = 2f;
    public int points = 10;
    public bool oneTime = true;
    private bool claimed;

    void Start()
    {
        // Auto-find player if spawned from a prefab where scene references aren't saved
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) player = playerObj.transform;
        }

        if (bubblePrefab != null)
        {
            currentBubble = Instantiate(bubblePrefab, transform);
            currentBubble.transform.localPosition = offset;
            objectCollider = currentBubble.GetComponentInChildren<Collider2D>();
            currentBubble.SetActive(true);
        }
    }

    void Update()
    {
        if (currentBubble == null || player == null) return;
        if (claimed && oneTime) return;
        if (DialogueManager.Instance != null && DialogueManager.Instance.isActive) return;
        if (CardChoiceUI.Instance != null && CardChoiceUI.Instance.IsOpen) return;

        bool inRange = Vector2.Distance(player.position, transform.position) <= interactRange;
        if (!inRange) return;

        bool spacePressed = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        bool clickedBubble = false;

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && objectCollider != null)
        {
            Vector2 worldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            clickedBubble = objectCollider.OverlapPoint(worldPos);
        }

        if (spacePressed || clickedBubble)
            getPoints();
    }

    void getPoints()
    {
        claimed = true;
        if (oneTime) currentBubble.SetActive(false);
        if (DialogueManager.Instance != null && dialogue != null)
            DialogueManager.Instance.StartDialogue(dialogue);
    }
}