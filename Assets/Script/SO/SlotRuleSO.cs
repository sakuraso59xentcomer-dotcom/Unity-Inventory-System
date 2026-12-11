using UnityEngine;
public abstract class SlotRulesSO : ScriptableObject
{
     public abstract bool Accepts(ItemData item);
}
