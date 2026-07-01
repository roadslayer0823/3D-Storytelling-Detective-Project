using System.Collections.Generic;
using UnityEngine;
using System;

[CreateAssetMenu(fileName = "CraftedItemData", menuName = "Data/Crafted Item")]
public class CraftedItemData : ScriptableObject
{
    public string id;
    public string itemName;
    public string description;
    public Sprite itemImage;

    [Header("Recipe")]
    public List<RecipeIngredient> recipe = new List<RecipeIngredient>();

    [Header("Stats")]
    public int atk;
    public int def;
    public string abilityDescription;

    [Header("Visual")]
    public GameObject prefab;
    public Sprite inventoryIcon;
}

[Serializable]
public class RecipeIngredient
{
    public MaterialData materialData;
    public int amount = 1;
}
