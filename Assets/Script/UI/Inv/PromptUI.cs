using UnityEngine;
using TMPro;
public class PromptUI : MonoBehaviour
{
    public static PromptUI Instance;
    [SerializeField] private float alphaSpeed;
    private TMP_Text _text;
    private CanvasGroup _canvasGroup;
    private Vector3 _offset;
    private Transform _target;
    private bool _canShow = false;
    private void Awake()
    {
        Instance = this;
        _text = GetComponent<TMP_Text>();
        _canvasGroup = GetComponent<CanvasGroup>();
    }
    private void Update()
    {
        float targetAlpha = 0;
        if (_canShow) targetAlpha = 1;
        if (!Mathf.Approximately(_canvasGroup.alpha, targetAlpha))
            _canvasGroup.alpha = Mathf.MoveTowards(_canvasGroup.alpha, targetAlpha, alphaSpeed * Time.deltaTime);
        if (_canShow && _target != null) transform.position = _target.position + _offset;
    }
    public void ShowPrompt(Transform target, Vector3 offset, string textShow)
    {
        _canShow = true;
        _target = target;
        _offset = offset;
        _text.text = textShow;
        transform.position = target.position + offset;
        _canvasGroup.alpha = 0;
    }
    public void HidePrompt()
    {
        _text.text = "";
        _canShow = false;
    }
}