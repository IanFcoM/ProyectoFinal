using UnityEngine;

public class SafeInteractable : MonoBehaviour
{
    [Header("UI de la caja fuerte")]
    public GameObject safePanel;        // panel que muestra el interior (se abre si está desbloqueada)
    public GameObject keypadPanel;      // panel del keypad (0-9 + Abrir/Cancelar)
    public string correctCode = "0212"; // código correcto
    public bool unlocked = false;       // si true, ya no pide código

    void Reset()
    {
        // si no se asignó, intentar autoencontrar (opcional)
        if (keypadPanel == null)
            keypadPanel = null;
        if (safePanel == null)
            safePanel = null;
    }

    // Llamado por el Interactable (o por PlayerManager vía currentInteractable.interactAction)
    public void Interact()
    {
        // Si ya está desbloqueada, toggle normal del panel interior
        if (unlocked)
        {
            if (safePanel == null)
            {
                Debug.LogWarning("[SafeInteractable] safePanel no asignado en " + gameObject.name);
                return;
            }

            bool wasOpen = safePanel.activeSelf;
            safePanel.SetActive(!wasOpen);

            // ocultar o mostrar botón según corresponda
            if (!wasOpen && PlayerManager.Instance != null)
                PlayerManager.Instance.HideInteractButton(GetComponent<Interactable>());
            else if (wasOpen && PlayerManager.Instance != null)
            {
                var inter = GetComponent<Interactable>();
                if (inter != null && inter.isInRange)
                    PlayerManager.Instance.ShowInteractButton(inter);
            }

            return;
        }

        // Si no está desbloqueada: abrir keypad (para introducir código)
        if (keypadPanel != null)
        {
            keypadPanel.SetActive(true);
            // esconder el botón para evitar re-click mientras el keypad está activo
            var inter = GetComponent<Interactable>();
            if (PlayerManager.Instance != null && inter != null)
                PlayerManager.Instance.HideInteractButton(inter);
        }
        else
        {
            Debug.LogWarning("[SafeInteractable] keypadPanel no asignado en " + gameObject.name);
        }
    }

    // Llamado desde SafeLockUIController cuando el código es correcto
    public void OnUnlockSucceeded()
    {
        unlocked = true;

        // cerrar keypad
        if (keypadPanel != null) keypadPanel.SetActive(false);

        // abrir contenido de la caja
        if (safePanel != null) safePanel.SetActive(true);

        // ocultar botón de interacción (estamos dentro)
        var inter = GetComponent<Interactable>();
        if (PlayerManager.Instance != null && inter != null)
            PlayerManager.Instance.HideInteractButton(inter);
    }

    // Llamado desde SafeLockUIController cuando el jugador cancela el keypad
    public void OnKeypadCancelled()
    {
        if (keypadPanel != null) keypadPanel.SetActive(false);

        // si el jugador sigue en rango, volver a mostrar botón de interacción
        var inter = GetComponent<Interactable>();
        if (PlayerManager.Instance != null && inter != null && inter.isInRange)
            PlayerManager.Instance.ShowInteractButton(inter);
    }

    // Cerrar el panel interior (botón rojo)
    public void ClosePanel()
    {
        if (safePanel != null && safePanel.activeSelf)
        {
            safePanel.SetActive(false);
            var inter = GetComponent<Interactable>();
            if (PlayerManager.Instance != null && inter != null && inter.isInRange)
                PlayerManager.Instance.ShowInteractButton(inter);
        }
    }
}