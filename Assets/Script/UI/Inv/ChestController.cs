using UnityEngine;

public class ChestController : InventoryContainer_new
{
    public static ChestController Instance;
    [SerializeField] private float maxDistance = 3f;
    public bool isOpen;
    private CanvasGroup _canvasGroup;
    private Transform _currentChestTransform;

    protected override void Awake()
    {
        base.Awake();
        _canvasGroup = GetComponent<CanvasGroup>();
        Instance = this;
    }

    private void Update()
    {
        if (!isOpen) return;
        var distance = Vector3.Distance(Player.Instance.transform.position, _currentChestTransform.position);
        if (!InventoryController_new.Instance.isOpen || distance > maxDistance) CloseCheast();

        RemoveItemController();
    }

    public override void UpdateSlot()
    {
        if (itemContainer == null) return;
        base.UpdateSlot();
    }

    public bool IsOpenFor(ItemContainer_new container)
    {
        if (!isOpen) return false;
        return itemContainer == container;
    }

    public void OpenCheast(ItemContainer_new container, Transform chestTransform)
    {
        itemContainer = container;
        _currentChestTransform = chestTransform;
        CloseHover();
        UpdateSlot();
        UI.instance.ActiviselfUi(_canvasGroup, 1, 50);
        _canvasGroup.blocksRaycasts = true;
        InventoryController_new.Instance.Open();
        InventoryController_new.Instance.SetInv(this);
        HotbarConrtoller_new.Instance.SetInv(this);
        isOpen = true;
    }

    public void CloseCheast()
    {
        if (!isOpen) return;
        _currentChestTransform = null;
        CloseHover();
        UI.instance.ActiviselfUi(_canvasGroup, 0, 5);
        _canvasGroup.blocksRaycasts = false;
        if (InventoryController_new.Instance.isOpen) InventoryController_new.Instance.Close();
        InventoryController_new.Instance.ResetInv();
        HotbarConrtoller_new.Instance.ResetInv();
        isOpen = false;
    }
}