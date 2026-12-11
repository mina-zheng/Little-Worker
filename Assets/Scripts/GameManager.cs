using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Global access point for other scripts
    public static GameManager Instance { get; private set; }

    public int points = 0;
    public List<card> owned = new List<card>();

    public bossDebuffAbstract currentBlind { get; private set; }
    private List<card> deck;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        currentBlind = allBlinds[Random.Range(0, allBlinds.Count)];
        currentBlind.OnStart(this);
        BuildDeck();

        Debug.Log(currentBlind.Name);

    }

    private static readonly List<bossDebuffAbstract> allBlinds = new List<bossDebuffAbstract>
    {
        new Propaganda(),
        new ExecutiveSupport(),
        new Greenwashing(),
        new Censorship(),
        new Nondisclosure()
    };

    public void AddCard(card c)
    {
        owned.Add(c);
        points = currentBlind.Score(owned, this);
        Debug.Log(points);
    }
    //public int ComputePoints()
    //{
    //    float additive = 0f;    
    //    float multiplier = 1f;  

    //    foreach (card c in owned)
    //    {
    //        int matches = CountMatches(c);
    //        additive += c.basePoints + c.multPoints * matches;
    //        multiplier *= Mathf.Pow(c.mult, matches);
    //    }
    //    if (owned.Count < 5) multiplier = 1f;
    //    return Mathf.RoundToInt(additive * multiplier);
    //}
    public int CountMatches(card c)
    {
        int matches = 0;
        foreach (card other in owned)
        {
            if (other == c) continue;   
            if (c.MatchesAny(other)) matches++;
        }
        return matches;
    }
    void BuildDeck()
    {
        deck = Resources.LoadAll<card>("Cards").ToList();
        for (int i = deck.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (deck[i], deck[j]) = (deck[j], deck[i]);
        }
    }
    public int ComputeNormalPoints()
    {
        float additive = 0f;
        float multiplier = 1f;

        foreach (card c in owned)
        {
            int matches = CountMatches(c);
            additive += c.basePoints + c.multPoints * matches;
            multiplier *= Mathf.Pow(c.mult, matches);
        }
        if (owned.Count < 5) multiplier = 1f;
        return Mathf.RoundToInt(additive * multiplier);
    }

    public List<card> DrawOffer()
    {
        var offer = new List<card>();

        for (int i = 0; i < 2; i++)
        {
            offer.Add(deck[0]);
            deck.RemoveAt(0);

        }
        return offer;
    }
    public int GetRequired(int baseRequired)
    {
        return currentBlind.Required(baseRequired);
    }


    public void Return(card c)
    {
        int idx = Random.Range(0, deck.Count + 1);
        deck.Insert(idx, c);
    }

    float CardScore(card c)
    {
        int matches = 0;
        foreach (card other in owned)
        {
            if (other == c) continue;  
            if (c.MatchesAny(other)) matches++;
        }
        return (c.basePoints + c.multPoints * matches);
    }
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
