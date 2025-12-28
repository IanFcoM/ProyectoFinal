/*using System.Collections;
using UnityEngine;

// Pon este componente en el whiteTestPanel (Panel blanco)
public class ClosePanelOnKey : MonoBehaviour
{
    // Nota: eliminamos la escucha de KeyCode.E. El cierre será solo por el botón rojo (OnClick)
    // o por llamadas públicas a Close() desde otros scripts.

    // Método público para el botón rojo (OnClick)
    public void Close()
    {
        // Cerrar el panel inmediatamente
        gameObject.SetActive(false);

        // Notificar al detector en el siguiente frame para evitar race conditions
        var det = FindFirstObjectByType<InteractionDetector>();
        if (det != null)
        {
            det.StartCoroutine(NotifyDetectorNextFrame(det));
        }
    }

    // Método para el NEW Input System: lo removemos (no queremos input por tecla/gamepad)
    // public void OnClose(UnityEngine.InputSystem.InputAction.CallbackContext ctx) { ... }

    IEnumerator NotifyDetectorNextFrame(InteractionDetector det)
    {
        yield return null; // esperar 1 frame
        if (det != null)
            det.ForceUpdate();
    }
}*/


