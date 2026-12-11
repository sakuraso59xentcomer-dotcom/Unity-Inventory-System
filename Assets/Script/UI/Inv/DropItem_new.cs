using System.Collections;
using UnityEngine;

public class DropItem_new : MonoBehaviour, IInteractable
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Rigidbody2D rigidbody2D;
    [SerializeField] private LayerMask collisionMask;
    [SerializeField] private float distanceCheakCollision;
    [SerializeField] private float maxSpeed = 5.5f;
    [SerializeField] private float maxTime = 0.5f;
    [SerializeField] private Vector3 textOffset;
    [SerializeField] public int count;
    [HideInInspector] public ItemData itemData;
    private InventoryContainer_new inventoryContainer_new;

    public void OnFocus()
    {
        var text = "Pick up(E)\n" + itemData.name + "(" + count + ")";
        PromptUI.Instance.ShowPrompt(transform, textOffset, text);
    }

    public void OffFocus() => PromptUI.Instance.HidePrompt();

    public void Interaction()
    {
        inventoryContainer_new.itemContainer.AddListItem(itemData, count);
        PickupFeed.Instance.Add(itemData, count);
        inventoryContainer_new.UpdateSlot();
        PromptUI.Instance.HidePrompt();
        Destroy(gameObject);
    }

    public void Drop(ItemData item, int countDrop, InventoryContainer_new inventoryContainer = null)
    {
        if (inventoryContainer != null) inventoryContainer_new = inventoryContainer;
        else inventoryContainer_new = InventoryController_new.Instance;
        spriteRenderer.sprite = item.icon;
        count = countDrop;
        itemData = item;
        StartCoroutine(DropRoutine());
    }

    private IEnumerator DropRoutine()
    {
        var t = 0f;
        Vector2 direction = Player.Instance.transform.right;
        while (t < maxTime)
        {
            var hit = Physics2D.Raycast(transform.position, direction, distanceCheakCollision, collisionMask);
            if (hit.collider != null)
            {
                Debug.Log("• The item cannot pass further because there is an obstacle ahead.");
                break;
            }

            t += Time.fixedDeltaTime;
            var progress = t / maxTime;
            var currentSpeed = Mathf.Lerp(4f, maxSpeed, progress);
            rigidbody2D.linearVelocity = direction * currentSpeed;
            yield return new WaitForFixedUpdate();
        }

        rigidbody2D.linearVelocity = Vector2.zero;
    }
}