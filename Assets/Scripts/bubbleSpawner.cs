using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class bubbleSpawner : MonoBehaviour
{
    public GameObject bubblePrefab;
    public Vector3 offset = new Vector3(0f, 1f, 0f);

    private GameObject currentBubble;
    public Transform player;
    private Collider2D objectCollider;

    public npcDialogue dialogue;
    public float gapRatio = 0.1f;
    public float interactRange = 2f;
    public int points = 10;
    public bool oneTime = true;
    private bool claimed;

    void Start()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) player = playerObj.transform;
        }

        if (bubblePrefab != null)
        {
            SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();   // the NPC's own sprite
            currentBubble = Instantiate(bubblePrefab, transform);

            PlaceBubble(sr);

            Debug.Log($"{name}: bubble at {currentBubble.transform.position}, sprite found: {sr != null}");

            objectCollider = currentBubble.GetComponentInChildren<Collider2D>();
            currentBubble.SetActive(true);
        }
    }
    void PlaceBubble(SpriteRenderer sr)
    {
        if (sr == null || sr.sprite == null)
        {
            currentBubble.transform.localPosition = offset;   
            return;
        }

        Bounds b = sr.bounds;
        float targetBottom = b.max.y + b.size.y * gapRatio;

        currentBubble.transform.position = new Vector3(b.center.x, targetBottom, transform.position.z);

        Image img = currentBubble.GetComponentInChildren<Image>();
        if (img != null)
        {
            Vector3[] c = new Vector3[4];
            img.rectTransform.GetWorldCorners(c);     
            float bottom = c[0].y;
            float centerX = (c[0].x + c[3].x) * 0.5f;
            currentBubble.transform.position += new Vector3(b.center.x - centerX, targetBottom - bottom, 0f);
        }

        Debug.Log($"{name}: bubble at {currentBubble.transform.position}, NPC at {transform.position}");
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