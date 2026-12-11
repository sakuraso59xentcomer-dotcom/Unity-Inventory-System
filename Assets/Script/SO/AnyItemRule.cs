using UnityEngine;
[CreateAssetMenu(menuName = "Inventory/SlotRules/AnyItemRule", fileName = "AnyItemRule")]
public class AnyItemRule : SlotRulesSO
{
    public override bool Accepts(ItemData item) => true;
}
