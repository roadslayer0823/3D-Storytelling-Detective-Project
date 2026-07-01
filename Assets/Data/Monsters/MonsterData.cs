using System.Collections.Generic;
using System;
using UnityEngine;

[CreateAssetMenu(fileName = "MonsterData", menuName = "Data/MonsterData")]
public class MonsterData : ScriptableObject
{
    public string id;
    public string monsterName;
    public int maxHP;
    public int atk;
    public string abilityDescription;

    [Header("Rewards")]
    public int coinsDropped;
    public List<DropChance> possibleDrops = new List<DropChance>();
}

[Serializable]
public class DropChance
{
    public MaterialData material;
    public float dropRate = 0.3f;
    public int minAmount = 1;
    public int maxAmount = 3;
}
