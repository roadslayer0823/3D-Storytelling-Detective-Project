using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CharacterData", menuName = "Data/Character")]
public class CharacterData : ScriptableObject
{
    public string characterID;
    public string characterName;
    public string race;

    [Header("Base Stats")]
    public int maxHP;
    public int baseATK;
    public int baseDEF;

    [Header("Starting Values")]
    public int startingCoins;

    [Header("Powers")]
    public List<PowerData> startingPowers = new List<PowerData>();
    public List<PowerData> availablePowers = new List<PowerData>();

    [Header("Visual")]
    public GameObject characterPrefab;
    public Sprite portrait;
}
