using UnityEngine;
using UnityEngine.InputSystem;

public class SuppliesInfo : MonoBehaviour
{

    [SerializeField] private RectTransform canvasRect;
    [SerializeField] private Vector2 _offsetInfo;
    private RectTransform _myInfoRect;

    private void Awake()
    {
        _myInfoRect = GetComponent<RectTransform>();

    }
    private void Update()
    {
        Vector2 screenPos = Mouse.current.position.ReadValue();
        MoveToScreenPosition(screenPos);
    }
    private void MoveToScreenPosition(Vector2 screenPos)
    {
        Vector2 localPoint;
        Camera cam = Camera.main;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPos, cam, out localPoint))
        {
            localPoint += _offsetInfo;
            _myInfoRect.anchoredPosition = localPoint;
        }
    }
}
