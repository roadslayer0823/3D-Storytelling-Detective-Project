using UnityEngine;

[CreateAssetMenu(fileName = "PowerData", menuName = "Data/PowerData")]
public class PowerData : ScriptableObject
{
    public string id;
    public string powerName;
    public string description;
    public float coolDown;
    public float duration;

    [Header("Stats")]
    public int atkBonus;
    public int defBonus;

    [Header("Visual")]
    public GameObject activationEffect;
    public Sprite icon;
}
