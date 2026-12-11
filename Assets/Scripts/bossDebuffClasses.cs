using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class Propaganda : bossDebuffAbstract
{
    public override string Name => "Propaganda";

    public override string Description => "Testimony cards have 2 power instead.";

    public override int Score(List<card> owned, GameManager gm)
    {
        float additive = 0f;
        float multiplier = 1f;

        foreach (card c in owned)
        {
            int matches = gm.CountMatches(c);
            int basePoints = c.basePoints;
            if (c.cardType == CardType.Testimony)
            {
                basePoints = 2;
            }
            additive += basePoints + c.multPoints * matches;
            multiplier *= Mathf.Pow(c.mult, matches);
        }
        if (owned.Count < 5) multiplier = 1f;
        return Mathf.RoundToInt(additive * multiplier);
    }


}
public class ExecutiveSupport: bossDebuffAbstract
{
    public override string Name => "BIGGERCORP";

    public override string Description => "BIGGERCORP.";

    public override int Score(List<card> owned, GameManager gm)
    {
        float additive = 0f;
        float multiplier = 1f;

        foreach (card c in owned)
        {
            int matches = gm.CountMatches(c);
            additive += c.basePoints + c.multPoints * matches;
            multiplier *= Mathf.Pow(c.mult, matches);
        }
        if (owned.Count < 5) multiplier = 1f;
        return Mathf.RoundToInt(additive * multiplier);
    }

    public override int Required(int baseRequired)
    {
        return baseRequired + 5;
    }


}

public class Greenwashing : bossDebuffAbstract
{
    public override string Name => "Greenwashing";

    public override string Description => "Environmental cards lose all bonuses.";

    public override int Score(List<card> owned, GameManager gm)
    {
        float additive = 0f;
        float multiplier = 1f;

        foreach (card c in owned)
        {
            int matches = gm.CountMatches(c);
            int multPoints = c.multPoints;
            if (c.cardPolicy == CardPolicy.Environmental) {
                multPoints = 0;
            }
            additive += c.basePoints + multPoints * matches;
            if (c.cardPolicy != CardPolicy.Environmental)
            {
                multiplier *= Mathf.Pow(c.mult, matches);
            }
        }
        if (owned.Count < 5) multiplier = 1f;
        return Mathf.RoundToInt(additive * multiplier);
    }

}

public class Nondisclosure : bossDebuffAbstract
{
    public override string Name => "Nondisclosure";

    public override string Description => "Economic cards lose all bonuses.";

    public override int Score(List<card> owned, GameManager gm)
    {
        float additive = 0f;
        float multiplier = 1f;

        foreach (card c in owned)
        {
            int matches = gm.CountMatches(c);
            int multPoints = c.multPoints;
            if (c.cardPolicy == CardPolicy.Economic)
            {
                multPoints = 0;
            }
            additive += c.basePoints + multPoints * matches;
            if (c.cardPolicy != CardPolicy.Economic)
            {
                multiplier *= Mathf.Pow(c.mult, matches);
            }
        }
        if (owned.Count < 5) multiplier = 1f;
        return Mathf.RoundToInt(additive * multiplier);
    }

}

public class Censorship : bossDebuffAbstract
{
    public override string Name => "Censorship";

    public override string Description => "Social cards lose all bonuses.";

    public override int Score(List<card> owned, GameManager gm)
    {
        float additive = 0f;
        float multiplier = 1f;

        foreach (card c in owned)
        {
            int matches = gm.CountMatches(c);
            int multPoints = c.multPoints;
            if (c.cardPolicy == CardPolicy.Social)
            {
                multPoints = 0;
            }
            additive += c.basePoints + multPoints * matches;
            if (c.cardPolicy != CardPolicy.Social)
            {
                multiplier *= Mathf.Pow(c.mult, matches);
                
            }
        }
        if (owned.Count < 5) multiplier = 1f;
        return Mathf.RoundToInt(additive * multiplier);
    }

}