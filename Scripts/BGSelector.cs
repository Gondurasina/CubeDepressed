using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BGSelector : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Image image;
    private void Start()
    {
        image = GetComponent<Image>();
        image.color = new Color(image.color.r, image.color.g, image.color.b, 0);
        //image.enabled = false;

    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        image.color = new Color(image.color.r, image.color.g, image.color.b , 1);
        //image.enabled = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        image.color = new Color(image.color.r, image.color.g, image.color.b, 0);
        //image.enabled = false;
    }
}
