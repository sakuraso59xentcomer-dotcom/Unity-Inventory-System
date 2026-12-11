using UnityEngine;

public abstract class ItemData : ScriptableObject, IShowDiscription
{
    [Header("General Settings")] public string ItemName;

    [TextArea(3, 10)] public string discription;

    public bool isUse;
    public Sprite icon;
    public GameObject prefab;
    public int maxStackSize;

    public string itemID;
    string IShowDiscription.showItem => ItemName;

    string IShowDiscription.showDiscription => discription;
}

public interface IShowDiscription
{
    string showItem { get; }
    string showDiscription { get; }

    public string DescriptionText()
    {
        var title = showItem.Trim();
        var description = showDiscription.Trim();
        return $"<b>{title}</b>\n{description}";
    }
}