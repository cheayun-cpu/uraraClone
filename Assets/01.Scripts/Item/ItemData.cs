using UnityEngine;

public enum ItemType
{
    hp,
    mp,
    equip
}

[CreateAssetMenu(fileName = "ItemData", menuName = "ScriptableObjects/ItemData")]

public class ItemData : ScriptableObject
{
    public string itemName;
    public float itemCost;
    public ItemType itemType;
    public float healAmount;
}
