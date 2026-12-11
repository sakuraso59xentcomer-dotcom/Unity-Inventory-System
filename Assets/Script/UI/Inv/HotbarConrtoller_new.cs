using UnityEngine;

public class HotbarConrtoller_new : InventoryContainer_new
{
    public static HotbarConrtoller_new Instance;
    [SerializeField] private ActiveItem activeItem;
    protected override void Awake()
    {
        base.Awake();
        Instance = this;
    }
    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.P))UpdateSlot();
        for (int i = 0; i < uiSlots_new.Count; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                SelectedSlot(uiSlots_new[i].rectTransform, i);
                break;
            }
        }
        if (!InventoryController_new.Instance.isOpen) RemoveItemController(selectedIndex,this);
        else if (hoverIndex >= 0) RemoveItemController(hoverIndex,this);
    }
    public override void SelectedSlot(RectTransform rectTransform, int index)
    {
        base.SelectedSlot(rectTransform, index);
        if (itemContainer.itemStacks[selectedIndex].itemData != null) UseSelectedItem();
        else activeItem.SelectedItem();
    }
    private void UseSelectedItem()
    {
        var item = itemContainer.itemStacks[selectedIndex].itemData;
        activeItem.SwitchItem(item);
    }
}