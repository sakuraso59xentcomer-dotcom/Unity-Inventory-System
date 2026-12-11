using System.Collections.Generic;
using UnityEngine;

public class InventoryContainer_new : MonoBehaviour
{
    [SerializeField] public ItemContainer_new itemContainer;
    [SerializeField] public GameObject dropPrefab;
    [SerializeField] public GameObject selectionFrame;
    [SerializeField] public InventoryContainer_new defaultInv;
    [HideInInspector] public InventoryContainer_new currentInv;
    public int selectedIndex = -1;
    public int hoverIndex = -1;
    public int removeIndex = -1;
    protected List<UiSlot_new> uiSlots_new = new();

    protected virtual void Awake()
    {
        uiSlots_new.AddRange(GetComponentsInChildren<UiSlot_new>());
        if (itemContainer == null) itemContainer = GetComponent<ItemContainer_new>();
        for (var i = 0; i < uiSlots_new.Count; i++) uiSlots_new[i].indexSlot = i;
        currentInv = defaultInv;
        UpdateSlot();
    }

    protected virtual void Reset() => itemContainer = GetComponent<ItemContainer_new>();

    public virtual void SetInv(InventoryContainer_new inv) => currentInv = inv;

    public virtual void ResetInv() => currentInv = defaultInv;

    public virtual int ReceiveItem(ItemData item, int count)
    {
        var targetContainer = currentInv.itemContainer;
        var targetSlots = currentInv.uiSlots_new;
        for (var i = 0; i < targetSlots.Count; i++)
        {
            if (targetSlots[i].rule.Accepts(item) && targetContainer.itemStacks[i].itemData == item)
                count = targetContainer.AddToSlot(item, count, i);
            if (count <= 0) break;
        }

        for (var i = 0; i < targetSlots.Count; i++)
        {
            if (targetSlots[i].rule.Accepts(item) && targetContainer.itemStacks[i].itemData == null)
                count = targetContainer.AddToSlot(item, count, i);
            if (count <= 0) break;
        }

        UpdateSlot();
        currentInv.UpdateSlot();
        return count;
    }

    public virtual void QuickMove(int slotIndex)
    {
        var stack = itemContainer.itemStacks[slotIndex];
        if (stack.itemData == null) return;
        var left = ReceiveItem(stack.itemData, stack.count);
        stack.count = left;
        UpdateSlot();
    }

    public virtual void UpdateSlot()
    {
        if (itemContainer.itemStacks.Count == uiSlots_new.Count)
            for (var i = 0; i < uiSlots_new.Count; i++)
                if (itemContainer.itemStacks[i].itemData == null || itemContainer.itemStacks[i].count <= 0)
                {
                    itemContainer.itemStacks[i].itemData = null;
                    itemContainer.itemStacks[i].count = 0;
                    uiSlots_new[i].UpdateIcon(null, 0);
                }
                else
                {
                    uiSlots_new[i].UpdateIcon(itemContainer.itemStacks[i].itemData, itemContainer.itemStacks[i].count);
                }
        else Debug.Log("count slots != count itemStacks");
    }

    public virtual void SelectedSlot(RectTransform rectTransform, int index)
    {
        selectedIndex = index;
        removeIndex = selectedIndex;
        if (selectionFrame.transform.parent == rectTransform) return;
        var rectTransformFrame = selectionFrame.GetComponent<RectTransform>();
        rectTransformFrame.SetParent(rectTransform, false);
        rectTransformFrame.SetAsFirstSibling();
        rectTransformFrame.anchoredPosition = Vector3.zero;
        if (!selectionFrame.activeSelf) selectionFrame.SetActive(true);
    }

    public virtual void HoverSelected(int index)
    {
        hoverIndex = index;
        removeIndex = hoverIndex;
    }

    public virtual void CloseHover()
    {
        hoverIndex = -1;
        removeIndex = hoverIndex;
    }

    public virtual void RemoveItemController() => RemoveItemController(removeIndex);

    public virtual void RemoveItemController(int index, InventoryContainer_new inventoryContainer = null)
    {
        if (index < 0 || index >= itemContainer.itemStacks.Count) return;
        if (itemContainer.itemStacks[index].itemData != null)
        {
            if (Input.GetKey(KeyCode.LeftControl))
            {
                if (Input.GetKeyDown(KeyCode.Q))
                {
                    itemContainer.RemoveItem(index, itemContainer.itemStacks[index].count, dropPrefab,
                        inventoryContainer);
                    UpdateSlot();
                }
            }
            else if (Input.GetKeyDown(KeyCode.Q))
            {
                itemContainer.RemoveItem(index, 1, dropPrefab, inventoryContainer);
                UpdateSlot();
            }
        }
    }
}