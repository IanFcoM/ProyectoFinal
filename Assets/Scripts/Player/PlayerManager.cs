using UnityEngine;
using UnityEngine.UI;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance;

    public GameObject interactButton; // El botón en la UI (GameObject)
    private Interactable currentInteractable;

    private void Awake()
    {
        Instance = this;
    }

    public void ShowInteractButton(Interactable interactable)
    {
        currentInteractable = interactable;
        if (interactButton != null)
            interactButton.SetActive(true);

        Debug.Log($"[PlayerManager] ShowInteractButton called. current={GetName(currentInteractable)}");
    }

    public void HideInteractButton(Interactable interactable)
    {
        // Normalmente ocultamos solo si coincide la referencia
        if (currentInteractable == interactable)
        {
            currentInteractable = null;
            if (interactButton != null)
                interactButton.SetActive(false);

            Debug.Log($"[PlayerManager] HideInteractButton: hid because reference matched ({GetName(interactable)})");
            return;
        }

        // Si no coincide, imprime info para depurar y NO forzamos el hide automáticamente
        Debug.LogWarning($"[PlayerManager] HideInteractButton called but currentInteractable != interactable. current={GetName(currentInteractable)} calledWith={GetName(interactable)}");
    }

    // Método que siempre oculta el botón (usar desde interactables cuando abren una UI)
    public void ForceHideInteractButton()
    {
        currentInteractable = null;
        if (interactButton != null)
            interactButton.SetActive(false);

        Debug.Log("[PlayerManager] ForceHideInteractButton: button hidden unconditionally.");
    }

    // Se llama desde el botón UI OnClick() o desde Update() al pulsar E
    public void OnInteractButtonPressed()
    {
        if (currentInteractable != null)
        {
            currentInteractable.interactAction?.Invoke();
        }
    }

    void Update()
    {
        // soporte de tecla E (opcional)
        if (currentInteractable != null && interactButton != null && interactButton.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.E))
                OnInteractButtonPressed();
        }
    }

    string GetName(Interactable i)
    {
        if (i == null) return "NULL";
        var mb = i as MonoBehaviour;
        if (mb == null) return i.ToString();
        return mb.gameObject.name;
    }
}
