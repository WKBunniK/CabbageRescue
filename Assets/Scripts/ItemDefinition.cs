using UnityEngine;

public enum ItemType { Cabbage, RepairKit }

[CreateAssetMenu(menuName = "Game/Item")]
public class ItemDefinition : ScriptableObject
{
    public string displayName;
    public ItemType type;
    [Min(0)] public int repairAmount;
}
