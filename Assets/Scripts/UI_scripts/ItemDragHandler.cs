using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ItemDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    Transform originalParent;
    CanvasGroup canvasGroup;

    // Start is called before the first frame update
    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent; //Guarda el objeto padre original
        transform.SetParent(transform.root); //Hace que posicione encima de cualquier otro canvas
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.6f; //Se vuelve ligeramente transparente mientras se arrastra el item
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position; //Hace que el Item se mueva con el ratón
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true; //Habilita el raycast
        canvasGroup.alpha = 1f; //Deja de ser ligeramente transparente

        Slot dropSlot = eventData.pointerEnter?.GetComponent<Slot>(); //Casilla en la que se pone el item
        if (dropSlot == null)
        {
            GameObject dropItem = eventData.pointerEnter;
            if (dropItem != null)
            {
                dropSlot = dropItem.GetComponentInParent<Slot>();
            }
        }
        Slot originalSlot = originalParent.GetComponent<Slot>();

        if (dropSlot != null)
        {
            //Si hay una casilla donde se suelta el item
            if (dropSlot.currentItem != null)
            {
                //Si la casilla ya tiene un item los intercambia
                dropSlot.currentItem.transform.SetParent(originalSlot.transform);
                originalSlot.currentItem = dropSlot.currentItem;
                dropSlot.currentItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            }
            else
            {
                originalSlot.currentItem = null;
            }

            transform.SetParent(dropSlot.transform);
            dropSlot.currentItem = gameObject;
        }
        else
        {
            //Si no hay casilla donde se suelta el item, lo devuelve a la casilla
            transform.SetParent(originalParent);
        }

        GetComponent<RectTransform>().anchoredPosition = Vector2.zero; //Center
    }
}