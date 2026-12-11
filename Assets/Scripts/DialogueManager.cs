using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    public GameObject panel;
    public Image portraitImage;
    public TMP_Text nameText;
    public TMP_Text dialogueText;

    public bool isActive { get; private set; }

    private npcDialogue data;
    private int idx;
    private bool typing;
    private Coroutine routine;
    private int startFrame;

    void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }
    public void StartDialogue(npcDialogue d)
    {
        if (isActive || d == null || d.dialogueLines.Length == 0) return;

        menuController.Instance.menuCanvas.SetActive(false);
        data = d;
        idx = 0;
        isActive = true;
        startFrame = Time.frameCount;

        nameText.text = d.npcName;
        portraitImage.sprite = d.npcPortrait;
        panel.SetActive(true);
        ShowLine();

    }
    void Update()
    {
        if (!isActive || Time.frameCount == startFrame) return; 

        bool pressed =
            (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) ||
            (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame);

        if (!pressed) return;

        if (typing) FinishTyping();
        else NextLine();
    }

    void ShowLine()
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(TypeLine(data.dialogueLines[idx]));
        
    }

    IEnumerator TypeLine(string line)
    {
        typing = true;
        dialogueText.text = line;
        dialogueText.maxVisibleCharacters = 0;
        dialogueText.ForceMeshUpdate();
        if (data.typingSpeed > 0f)
        {
            for (int i = 1; i <= line.Length; i++)
            {
                dialogueText.maxVisibleCharacters = i;
                yield return new WaitForSeconds(data.typingSpeed);
            }
        }
        dialogueText.maxVisibleCharacters = int.MaxValue;
        typing = false;

        bool auto = data.autoProgressLines != null
                    && idx < data.autoProgressLines.Length
                    && data.autoProgressLines[idx];
        if (auto)
        {
            yield return new WaitForSeconds(data.autoProgressDelay);
            NextLine();
        }
    }
    void NextLine()
    {
        idx++;
        if (idx >= data.dialogueLines.Length) EndDialogue();
        else ShowLine();
    }
    void FinishTyping()
    {
        if (routine != null) StopCoroutine(routine);
        dialogueText.maxVisibleCharacters = int.MaxValue;
        typing = false;
    }

    void EndDialogue()
    {
        if (routine != null) StopCoroutine(routine);
        panel.SetActive(false);
        isActive = false;

        if (data.isBoss)
        {
            int score = GameManager.Instance.points;
            int needed = GameManager.Instance.GetRequired(data.winPoints); 
            bool won = score >= needed;
            if (BossResultUI.Instance != null)
            {
                score -= CardChoiceUI.Instance.lostPoints;
                BossResultUI.Instance.Show(won, score, needed);
            }
            else
                Debug.Log(won ? $"WIN {score}/{data.winPoints}" : $"LOSE {score}/{data.winPoints}");
            return;
        }

        if (!data.givesCards) return;

        var offer = GameManager.Instance.DrawOffer();
        if (offer != null && CardChoiceUI.Instance != null)
        {
            CardChoiceUI.Instance.Show(offer[0], offer[1]);
        }

    }

    public void DrawNew()
    {
        var newOffer = GameManager.Instance.DrawOffer();
        if (newOffer != null && CardChoiceUI.Instance != null)
        {
            CardChoiceUI.Instance.Show(newOffer[0], newOffer[1]);
        }


    }


}
