using UnityEngine;

public class InventoryController_new : InventoryContainer_new
{
    public static InventoryController_new Instance;
    private CanvasGroup _canvasGroup;
    public bool isOpen = false;

    protected override void Awake()
    {
        base.Awake();
        Instance = this;
        _canvasGroup = GetComponent<CanvasGroup>();
    }

    private void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (!isOpen) Open();
            else Close();
        }

        DebugAddBinds();
        RemoveItemController();
    }

    public void Open()
    {
        UI.instance.ActiviselfUi(_canvasGroup, 1, 5);
        _canvasGroup.blocksRaycasts = true;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        isOpen = true;
    }

    public void Close()
    {
        UI.instance.ActiviselfUi(_canvasGroup, 0, 5);
        _canvasGroup.blocksRaycasts = false;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        CloseHover();
        isOpen = false;
    }

    private void DebugAddBinds()
    {
        if (!Input.GetKeyDown(KeyCode.F1) && !Input.GetKeyDown(KeyCode.F2) && !Input.GetKeyDown(KeyCode.F3)) return;

        ItemData firstItem = itemContainer.itemStacks[0].itemData;
        if (firstItem == null)
        {
            Debug.Log("Слот 0 пустой, нечего добавлять");
            return;
        }

        if (Input.GetKeyDown(KeyCode.F1)) DebugAdd(firstItem, 1);
        if (Input.GetKeyDown(KeyCode.F2)) DebugAdd(firstItem, 10);
        if (Input.GetKeyDown(KeyCode.F3)) DebugAdd(firstItem, firstItem.maxStackSize * 7);
    }

    private void DebugAdd(ItemData item, int amount)
    {
        Debug.Log("Добавляю " + amount + " x " + item.name);
        itemContainer.AddListItem(item, amount);
        UpdateSlot();
    }
}