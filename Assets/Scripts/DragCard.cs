using UnityEngine;
using UnityEngine.EventSystems;

public class DragCard : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    RectTransform rect;
    Vector2 startPos;

    public Canvas canvas;
    public RectTransform readerArea;
    public TapManager tapManager;

    void Start()
    {
        rect = GetComponent<RectTransform>();
        startPos = rect.anchoredPosition;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {

    }

    public void OnDrag(PointerEventData eventData)
    {
        rect.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (RectTransformUtility.RectangleContainsScreenPoint(
            readerArea,
            rect.position,
            null))
        {
            tapManager.CardTapped();
        }
        else
        {
            rect.anchoredPosition = startPos;
        }
    }

    public void ResetCard()
    {
        rect.anchoredPosition = startPos;
    }
}