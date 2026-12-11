using UnityEngine;

public class Chest : MonoBehaviour, IInteractable
{
    private const string OPEN = "Open";
    private static readonly int Open = Animator.StringToHash(OPEN);
    private Animator _animator;
    private ItemContainer_new _itemContainer;

    private void Awake()
    {
        _itemContainer = GetComponent<ItemContainer_new>();
        _animator = GetComponent<Animator>();
    }

    public void OnFocus() => PromptUI.Instance.ShowPrompt(transform, Vector2.zero, "E");

    public void OffFocus() => PromptUI.Instance.HidePrompt();

    public void Interaction()
    {
        if (ChestController.Instance.IsOpenFor(_itemContainer))
        {
            ChestController.Instance.CloseCheast();
            if (_animator.runtimeAnimatorController != null)
                _animator.SetBool(Open, false); //Play open animation if controller is assigned
        }
        else
        {
            ChestController.Instance.OpenCheast(_itemContainer, transform);
            if (_animator.runtimeAnimatorController != null)
                _animator.SetBool(Open, true); //Play open animation if controller is assigned
        }
    }
}