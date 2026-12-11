using UnityEngine;
[CreateAssetMenu(menuName = "Inventory/SlotRules/UsableItemRule", fileName = "UsableItemRule")]
public class UsableItemRule : SlotRulesSO
{
    public override bool Accepts(ItemData item)
    {
        if (item == null) return true;
        else
        {
            if (item.isUse) return true;
            else return false;
        }
    }
}
