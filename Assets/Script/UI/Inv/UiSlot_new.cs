using UnityEngine.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class UiSlot_new : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler,
    IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text countText;
    [SerializeField] public SlotRulesSO rule;

    public struct SavedIconState
    {
        public Vector2 anchorMin;
        public Vector2 anchorMax;
        public Vector2 pivot;
        public Vector2 anchoredPosition;
        public Vector2 sizeDelta;
        public Vector3 localScale;
        public int siblingIndex;
    }

    private SavedIconState _savedIconState;
    private bool _isDragging;
    [SerializeField] private ItemData currentItem;
    private InventoryContainer_new _inventoryContainer_New;
    public RectTransform rectTransform;
    public int indexSlot;

    private void Awake()
    {
        _inventoryContainer_New = GetComponentInParent<InventoryContainer_new>();
        rectTransform = GetComponent<RectTransform>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (currentItem == null || Input.GetKey(KeyCode.LeftShift)) return;
        DescriptionItemTMP.Instance.showDiscription = false;
        RectTransform imageTransform = icon.rectTransform;
        _savedIconState.anchorMin = imageTransform.anchorMin;
        _savedIconState.anchorMax = imageTransform.anchorMax;
        _savedIconState.pivot = imageTransform.pivot;
        _savedIconState.sizeDelta = imageTransform.sizeDelta;
        _savedIconState.anchoredPosition = imageTransform.anchoredPosition;
        _savedIconState.localScale = imageTransform.localScale;
        _savedIconState.siblingIndex = imageTransform.GetSiblingIndex();
        _isDragging = true;
        imageTransform.SetParent(transform.root, false);
        imageTransform.SetAsLastSibling();
        icon.raycastTarget = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!_isDragging) return;
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(icon.rectTransform, eventData.position,
                eventData.pressEventCamera, out Vector3 worldPoint)) icon.transform.position = worldPoint;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        UiSlot_new targetSlot = null;
        if (!_isDragging) return;
        if (currentItem == null) return;
        var sourceContainer = _inventoryContainer_New.itemContainer;
        var sourceIndex = indexSlot;
        var sourceItem = currentItem;
        GameObject targetObject = eventData.pointerEnter;
        if (targetObject != null)
        {
            targetSlot = targetObject.GetComponentInParent<UiSlot_new>();
            if (targetSlot != null)
            {
                var targetContainer = targetSlot._inventoryContainer_New.itemContainer;
                var targetIndex = targetSlot.indexSlot;
                var targetItem = targetSlot.currentItem;
                if (sourceItem == targetItem)
                    targetContainer.MergeStack(sourceContainer.itemStacks[sourceIndex],
                        targetContainer.itemStacks[targetIndex]);
                else if (this.rule.Accepts(targetItem) && targetSlot.rule.Accepts(sourceItem))
                    sourceContainer.swapItem(sourceContainer, sourceIndex, targetContainer, targetIndex);
            }
        }
        else
            sourceContainer.RemoveItem(sourceIndex, sourceContainer.itemStacks[sourceIndex].count,
                _inventoryContainer_New.dropPrefab);

        _inventoryContainer_New.UpdateSlot();
        if (targetSlot != null) targetSlot._inventoryContainer_New.UpdateSlot();
        _isDragging = false;
        RectTransform imageTransform = icon.rectTransform;
        imageTransform.SetParent(transform, false);
        imageTransform.SetSiblingIndex(_savedIconState.siblingIndex);
        imageTransform.anchorMin = _savedIconState.anchorMin;
        imageTransform.anchorMax = _savedIconState.anchorMax;
        imageTransform.pivot = _savedIconState.pivot;
        imageTransform.sizeDelta = _savedIconState.sizeDelta;
        imageTransform.anchoredPosition = _savedIconState.anchoredPosition;
        imageTransform.localScale = _savedIconState.localScale;
        icon.raycastTarget = true;
        DescriptionItemTMP.Instance.showDiscription = true;
        if (targetSlot != null) DescriptionItemTMP.Instance.Show(targetSlot.currentItem);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (Input.GetKey(KeyCode.LeftShift))
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                _inventoryContainer_New.QuickMove(indexSlot);
                DescriptionItemTMP.Instance.Hide();
                return;
            }
        }

        if (_inventoryContainer_New.selectionFrame != null && eventData.button == PointerEventData.InputButton.Left)
            _inventoryContainer_New.SelectedSlot(rectTransform, indexSlot);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _inventoryContainer_New.HoverSelected(indexSlot);
        if (currentItem != null) DescriptionItemTMP.Instance.Show(currentItem);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        DescriptionItemTMP.Instance.Hide();
        _inventoryContainer_New.CloseHover();
    }
    public void UpdateIcon(ItemData itemData, int count)
    {
        if (count <= 0)
        {
            icon.enabled = false;
            icon.sprite = null;
        }
        else
        {
            icon.sprite = itemData.icon;
            icon.enabled = true;
        }
        if (count > 1) countText.text = count.ToString();
        else countText.text = "";
        currentItem = itemData;
    }
}