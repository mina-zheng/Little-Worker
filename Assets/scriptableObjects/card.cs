using UnityEngine;

public enum CardType
{
    Testimony,
    Evidence,
    Action
}

public enum CardPolicy
{
    Environmental,
    Social,
    Economic
}

public enum ConditionKind { Policy, Type }

[System.Serializable]
public class CardCondition
{
    public ConditionKind kind;
    public CardPolicy policy;
    public CardType type;

    public bool Matches(card c) // for ORs
    {
        return kind == ConditionKind.Policy ? c.cardPolicy == policy
                                            : c.cardType == type;
    }


}
[System.Serializable]
public class ConditionGroup
{
    public CardCondition[] all;   // every condition here must match

    public bool Matches(card c)
    {
        if (all == null || all.Length == 0) return false;
        foreach (var cond in all)
            if (!cond.Matches(c)) return false;
        return true;
    }
}


[CreateAssetMenu(fileName = "card", menuName = "card")]
public class card : ScriptableObject
{
    public Sprite cardArt;
    public string cardName;
    public string cardDescription;

    public CardType cardType;

    public CardPolicy cardPolicy;

    public int basePoints;

    public int multPoints;

    public float mult = 1f;

    public ConditionGroup[] anyOf;
    public bool MatchesAny(card other)
    {
        if (anyOf == null) return false;
        foreach (var group in anyOf)
            if (group.Matches(other)) return true;
        return false;
    }
}
