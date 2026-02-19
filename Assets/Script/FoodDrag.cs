using UnityEngine;
using UnityEngine.EventSystems;

public class FoodDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private Vector3 startPosition;
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Transform originalParent;

    public PetNeeds petNeeds;
    public float foodValue = 20f;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        startPosition = rectTransform.anchoredPosition;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent;
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.7f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / transform.lossyScale.x;

        // ПРОВЕРКА: Если мы над котиком во время перетаскивания
        if (eventData.pointerEnter != null && eventData.pointerEnter.CompareTag("Player"))
        {
            petNeeds.SetMouthState(true);
        }
        else
        {
            petNeeds.SetMouthState(false);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;

        if (eventData.pointerEnter != null && eventData.pointerEnter.CompareTag("Player"))
        {
            petNeeds.Feed(foodValue);
        }

        petNeeds.SetMouthState(false);
        rectTransform.anchoredPosition = startPosition;
    }
}