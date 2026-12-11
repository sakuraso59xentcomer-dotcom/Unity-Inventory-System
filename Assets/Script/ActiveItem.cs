using UnityEngine;

public class ActiveItem : MonoBehaviour
{
    public bool isActiveItem = false;
    private GameObject _currentItem;
    public void SwitchItem(ItemData itemData)
    {
        isActiveItem = true;
        if (_currentItem != null) Destroy(_currentItem);
        _currentItem = Instantiate(itemData.prefab, transform);
    }
    public void SelectedItem()
    {
        if (_currentItem != null) Destroy(_currentItem);
        isActiveItem = false;
    }
}
