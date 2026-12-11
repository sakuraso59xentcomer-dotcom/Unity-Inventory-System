using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI : MonoBehaviour
{
    public static UI instance;
    private readonly Dictionary<CanvasGroup, Coroutine> _activeFadeCoroutines = new();
    private Coroutine _textCoroutine;
    private void Awake() =>   instance = this;
    public void ActiviselfUi(CanvasGroup canvasGroup, float targetAlpha, float speedOpen)
    {
        if (_activeFadeCoroutines.ContainsKey(canvasGroup) && _activeFadeCoroutines[canvasGroup] != null)
            StopCoroutine(_activeFadeCoroutines[canvasGroup]);
        _activeFadeCoroutines[canvasGroup] = StartCoroutine(FadeUI(canvasGroup, targetAlpha, speedOpen));
    }
    private IEnumerator FadeUI(CanvasGroup canvasGroup, float targetAlpha, float speedOpen)
    {
        while (!Mathf.Approximately(canvasGroup.alpha, targetAlpha))
        {
            canvasGroup.alpha = Mathf.MoveTowards(canvasGroup.alpha, targetAlpha, speedOpen * Time.deltaTime);
            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
    }
  
}