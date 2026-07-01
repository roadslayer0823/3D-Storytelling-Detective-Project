using UnityEngine;

[CreateAssetMenu(fileName = "RarityWeightData", menuName = "Data/RarityWeightData")]
public class RarityWeightData : ScriptableObject
{
    [Header("Rarity Weights (Higher = More Common)")]
    public float commonWeight = 50f;
    public float uncommonWeight = 30f;
    public float rareWeight = 15f;
    public float epicWeight = 4f;
    public float legendaryWeight = 1f;

    public float GetWeight(MaterialRarity rarity)
    {
        switch (rarity)
        {
            case MaterialRarity.Common:      return commonWeight;
            case MaterialRarity.Uncommon:    return uncommonWeight;
            case MaterialRarity.Rare:        return rareWeight;
            case MaterialRarity.Epic:        return epicWeight;
            case MaterialRarity.Legendary:   return legendaryWeight;
            default: return 1f;
        }
    }

    public float GetTotalWeight()
    {
        return commonWeight + uncommonWeight + rareWeight + epicWeight + legendaryWeight;
    }
}
