using UnityEngine;
using UnityEngine.UI;

public class PaperNoteUI : MonoBehaviour
{
    public static PaperNoteUI Instance { get; private set; }

    public GameObject panel;    // Panel que contiene la Image y el CloseButton
    public Image noteImage;     // Image dentro del panel donde se mostrará la sprite
    public Button closeButton;  // Botón cerrar
    public bool blockPlayerWhenOpen = true; // opcion para bloquear movimiento (si tienes control)
    public Behaviour playerControllerToDisable; // arrastra aquí el componente que controla al jugador (opcional)

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        if (panel != null) panel.SetActive(false);

        if (closeButton != null)
        {
            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(Close);
        }
    }

    /// <summary>Abre el panel y muestra la sprite dada.</summary>
    public void Open(Sprite sprite)
    {
        if (noteImage != null) noteImage.sprite = sprite;
        if (panel != null) panel.SetActive(true);

        if (blockPlayerWhenOpen && playerControllerToDisable != null)
            playerControllerToDisable.enabled = false;
    }

    /// <summary>Cierra el panel.</summary>
    public void Close()
    {
        if (panel != null) panel.SetActive(false);

        if (blockPlayerWhenOpen && playerControllerToDisable != null)
            playerControllerToDisable.enabled = true;
    }

    // Conveniencia: selector vacío para el inspector si quieres asignar al Button de Interact
    public void OpenCurrent(Sprite sprite) => Open(sprite);
}
