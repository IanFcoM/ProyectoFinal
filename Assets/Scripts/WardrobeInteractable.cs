using UnityEngine;

public class WardrobeInteractable : MonoBehaviour
{
    [Header("Panel UI (toggle)")]
    public GameObject whiteTestPanel; // el panel blanco en el Canvas

    // Método público que conectas al UnityEvent del Interactable
    public void Interact()
    {
        if (whiteTestPanel == null)
        {
            Debug.LogWarning("[WardrobeInteractable] whiteTestPanel no asignado en " + gameObject.name);
            return;
        }

        // toggle
        bool wasOpen = whiteTestPanel.activeSelf;
        whiteTestPanel.SetActive(!wasOpen);

        // Si abrimos, esconder el botón de interacción (evitar reabrir/parpadeo)
        if (!wasOpen && PlayerManager.Instance != null)
        {
            PlayerManager.Instance.HideInteractButton(GetComponent<Interactable>());
        }
        // Si cerramos, pedir a PlayerManager que muestre botón si aún estamos en rango
        else if (wasOpen && PlayerManager.Instance != null)
        {
            var inter = GetComponent<Interactable>();
            if (inter != null && inter.isInRange)
                PlayerManager.Instance.ShowInteractButton(inter);
        }
    }

    // Método público para el botón rojo del panel (OnClick)
    public void ClosePanel()
    {
        if (whiteTestPanel != null && whiteTestPanel.activeSelf)
        {
            whiteTestPanel.SetActive(false);

            var inter = GetComponent<Interactable>();
            if (PlayerManager.Instance != null && inter != null && inter.isInRange)
                PlayerManager.Instance.ShowInteractButton(inter);
        }
    }
}