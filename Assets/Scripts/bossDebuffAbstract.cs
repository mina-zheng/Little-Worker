using UnityEngine;
using System.Collections.Generic;

public abstract class bossDebuffAbstract
{
    public abstract string Name { get; }

    public abstract string Description { get; }

    private static Dictionary<string, Sprite> sprites;
    public Sprite Image
    {
        get
        {
            if (sprites == null)
            {
                sprites = new Dictionary<string, Sprite>();
                foreach (Sprite s in Resources.LoadAll<Sprite>("bossCards/boss_cards"))
                    sprites[s.name] = s;
            }
            sprites.TryGetValue(Name, out Sprite sprite);
            return sprite;
        }
    }
    public abstract int Score(List<card> owned, GameManager gm);
    public virtual void OnStart(GameManager gm) { }

    public virtual int Required(int baseRequired) => baseRequired;
}
