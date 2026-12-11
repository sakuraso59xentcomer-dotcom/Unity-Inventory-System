using UnityEngine;

public class PickupFeed : MonoBehaviour
{
    public static PickupFeed Instance;
    [SerializeField] private PickupEntry prefab;

    private void Awake() => Instance = this;

    public void Add(ItemData item, int count)
    {
        PickupEntry pickupEntry = Instantiate(prefab, transform);
        pickupEntry.SetData(item, count);
    }
}