using TMPro;
using UnityEngine;

public class DescriptionItemTMP : MonoBehaviour
{
    public static DescriptionItemTMP Instance;
    [SerializeField] private Vector2 _distance = new(15, 15);
    [SerializeField] private float alphaSpeed = 5f;
    [SerializeField] private TMP_Text _text;
    [SerializeField] private float _targetAlpha;
    public bool showDiscription = true;
    private Canvas _canvas;
    private CanvasGroup _canvasGroup;
    private RectTransform _canvasTransfro;
    private RectTransform _rectTransform;

    private void Awake()
    {
        Instance = this;
        _text = GetComponentInChildren<TMP_Text>();
        _rectTransform = GetComponent<RectTransform>();
        _canvas = GetComponentInParent<Canvas>();
        _canvasTransfro = _canvas.GetComponent<RectTransform>();
        _canvasGroup = GetComponent<CanvasGroup>();
    }

    private void Update()
    {
        if (_canvasGroup == null) return;
        if (!Mathf.Approximately(_canvasGroup.alpha, _targetAlpha))
            _canvasGroup.alpha = Mathf.MoveTowards(_canvasGroup.alpha, _targetAlpha, alphaSpeed * Time.deltaTime);
    }

    private void LateUpdate()
    {
        if (_canvasGroup.alpha > 0)
            FollowMouse();
    }

    public void Show(IShowDiscription discriptionItem)
    {
        if (!showDiscription || discriptionItem == null) return;
        var text = discriptionItem.DescriptionText();
        _text.text = text;
        _targetAlpha = 1f;
    }

    public void Hide()
    {
        _targetAlpha = 0f;
        if (_canvasGroup.alpha <= 0) _text.text = "";
    }

    private void FollowMouse()
    {
        Vector2 mousePos = Input.mousePosition;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvasTransfro, mousePos, _canvas.worldCamera,
                out var localPosition))
        {
            var targetPosition = localPosition + _distance;
            var roundedX = Mathf.Round(targetPosition.x);
            var roundedY = Mathf.Round(targetPosition.y);
            _rectTransform.anchoredPosition = new Vector2(roundedX, roundedY);
        }
    }
}