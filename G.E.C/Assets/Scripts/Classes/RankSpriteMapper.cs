using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

[Serializable]
public struct RankSpriteMapping
{
    public string rankLetter;
    public Sprite rankSprite; 
}

public class RankSpriteMapper : MonoBehaviour
{
    [Header("Rank Sprite Mappings")]
    public List<RankSpriteMapping> mappings;

    private Dictionary<string, Sprite> spriteLookup = new Dictionary<string, Sprite>();

    void Awake()
    {
        foreach (var mapping in mappings)
        {
            if (!string.IsNullOrEmpty(mapping.rankLetter) && mapping.rankSprite != null)
            {
                string normalizedRank = mapping.rankLetter.ToUpper();
                if (!spriteLookup.ContainsKey(normalizedRank))
                {
                    spriteLookup.Add(normalizedRank, mapping.rankSprite);
                }
            }
        }
    }

    public Sprite GetSpriteForRank(string rank)
    {
        if (string.IsNullOrEmpty(rank)) return null;

        string normalizedRank = rank.ToUpper();

        if (spriteLookup.TryGetValue(normalizedRank, out Sprite sprite))
        {
            return sprite;
        }
        return null; 
    }
}