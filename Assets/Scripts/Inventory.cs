using UnityEngine;

public class Inventory : MonoBehaviour
{
    [Min(1)] public int capacity = 3;

    public int Cabbages { get; private set; }
    public int RepairKits { get; private set; }
    public int RepairPoints { get; private set; }
    public int Count => Cabbages + RepairKits;

    public bool TryAdd(ItemDefinition item)
    {
        if (Count >= capacity) return false;

        if (item.type == ItemType.Cabbage)
            Cabbages++;
        else
        {
            RepairKits++;
            RepairPoints += item.repairAmount;
        }
        return true;
    }

    public void Clear()
    {
        Cabbages = 0;
        RepairKits = 0;
        RepairPoints = 0;
    }
}
