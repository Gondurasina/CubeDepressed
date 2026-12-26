using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class ClickDebug : MonoBehaviour, IPointerDownHandler, IPointerClickHandler
{
    public void OnPointerDown(PointerEventData eventData) => Debug.Log("Down дошел до кнопки");
    public void OnPointerClick(PointerEventData eventData) => Debug.Log("Click дошел до кнопки");

    void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            var ped = new PointerEventData(EventSystem.current)
            {
                position = Mouse.current.position.ReadValue()
            };
            var results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(ped, results);
            foreach (var r in results)
                Debug.Log($"Под курсором: {r.gameObject.name} | depth: {r.depth}");
        }
    }
}