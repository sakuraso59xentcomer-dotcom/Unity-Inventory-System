using System;
using System.Collections.Generic;
using UnityEngine;

public class ItemContainer_new : MonoBehaviour
{
    public List<ItemStack> itemStacks;

    public void swapItem(ItemContainer_new fromContainer, int fromIndex, ItemContainer_new toContainer, int toIndex)
    {
        var tempItem = fromContainer.itemStacks[fromIndex].itemData;
        var tempCount = fromContainer.itemStacks[fromIndex].count;
        fromContainer.itemStacks[fromIndex].itemData = toContainer.itemStacks[toIndex].itemData;
        fromContainer.itemStacks[fromIndex].count = toContainer.itemStacks[toIndex].count;
        toContainer.itemStacks[toIndex].itemData = tempItem;
        toContainer.itemStacks[toIndex].count = tempCount;
    }

    public void AddListItem(ItemData item, int amount)
    {
        amount = FindExistingStack(item, amount);
        if (amount > 0) amount = FindNewStack(item, amount);
    }

    public int AddToSlot(ItemData item, int count, int index)
    {
        if (itemStacks[index].itemData == null)
        {
            itemStacks[index].itemData = item;
            var add = Math.Min(item.maxStackSize, count);
            itemStacks[index].count = add;
            count -= add;
        }

        if (itemStacks[index].itemData == item)
        {
            var space = item.maxStackSize - itemStacks[index].count;
            var add = Math.Min(space, count);
            itemStacks[index].count += add;
            count -= add;
        }

        return count;
    }

    public void RemoveItem(int indexItem, int countRemove, GameObject prefab,
        InventoryContainer_new inventoryContainer = null)
    {
        var finalCount = itemStacks[indexItem].count - countRemove;
        itemStacks[indexItem].count = Mathf.Max(0, finalCount);
        var drop = Instantiate(prefab, Player.Instance.transform.position, Quaternion.identity, null);
        if (inventoryContainer != null)
            drop.GetComponent<DropItem_new>().Drop(itemStacks[indexItem].itemData, countRemove, inventoryContainer);
        else drop.GetComponent<DropItem_new>().Drop(itemStacks[indexItem].itemData, countRemove);
    }

    public void MergeStack(ItemStack sourceStack, ItemStack targetStack)
    {
        var space = targetStack.itemData.maxStackSize - targetStack.count;
        var add = Math.Min(space, sourceStack.count);
        targetStack.count += add;
        sourceStack.count -= add;
    }

    private int FindExistingStack(ItemData newItemData, int amountItem)
    {
        for (var i = 0; i < itemStacks.Count; i++)
            if (itemStacks[i].itemData == newItemData && itemStacks[i].count < newItemData.maxStackSize)
            {
                var space = newItemData.maxStackSize - itemStacks[i].count;
                var add = Math.Min(space, amountItem);
                itemStacks[i].count += add;
                amountItem -= add;
            }

        return amountItem;
    }

    private int FindNewStack(ItemData newItemData, int amountItem)
    {
        for (var i = 0; i < itemStacks.Count; i++)
        {
            if (itemStacks[i].itemData == null)
            {
                itemStacks[i].itemData = newItemData;
                var add = Math.Min(newItemData.maxStackSize, amountItem);
                itemStacks[i].count = add;
                amountItem -= add;
            }
            if(amountItem <= 0) break;
        }


        return amountItem;
    }

    [Serializable]
    public class ItemStack
    {
        public ItemData itemData;
        public int count;
    }
}