using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class PickupEntry : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text text;
    [SerializeField] private CanvasGroup canvasGroup;

    public void SetData(ItemData item, int count)
    {
        icon.sprite = item.icon;
        string itemText = "+" + item.ItemName + "(" + count + ")";
        text.text = itemText;
        UI.instance.ActiviselfUi(canvasGroup, 1, 7);
        StartCoroutine(Delete());
    }

    private IEnumerator Delete()
    {
        yield return new WaitForSeconds(1.5f);
        UI.instance.ActiviselfUi(canvasGroup, 0, 7);
        yield return new WaitForSeconds(0.4f);
        Destroy(gameObject);
    }
}