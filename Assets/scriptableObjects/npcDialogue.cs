using UnityEngine;

[CreateAssetMenu(fileName = "npcDialogue", menuName = "npcDialogue")]
public class npcDialogue : ScriptableObject
{
    public string npcName;
    public GameObject mapPrefab;
    public Sprite npcPortrait;
    public string[] dialogueLines;
    public bool[] autoProgressLines;
    public float typingSpeed;
    public float voicePitch = 1f;

    public float autoProgressDelay = 1.5f;

    public bool givesCards = true;  // for normal NPCS, false for boss
    public bool isBoss = false;
    public int winPoints = 28;
}