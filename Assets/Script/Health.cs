using UnityEngine;
using UnityEngine.EventSystems;

public class Health : MonoBehaviour
{
    private void Update()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
        if (Input.GetMouseButtonDown(0)) Debug.Log("Health +20");
    }
}