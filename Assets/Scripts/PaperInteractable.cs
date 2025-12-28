using UnityEngine;

[RequireComponent(typeof(Interactable))]
public class PaperInteractable : MonoBehaviour
{
    public Sprite noteSprite;
    public bool destroyOnOpen = false;

    // Método público que debes enlazar al Interactable.interactAction (desde el inspector)
    public void ShowNote()
    {
        if (noteSprite == null)
        {
            Debug.LogWarning($"[PaperInteractable] No hay noteSprite asignada en {name}");
            return;
        }

        if (PaperNoteUI.Instance == null)
        {
            Debug.LogError($"[PaperInteractable] No se encontró PaperNoteUI en la escena. Añade PaperNoteUI al Canvas.");
            return;
        }

        PaperNoteUI.Instance.Open(noteSprite);

        if (destroyOnOpen)
        {
            // Si quieres que se destruya inmediatamente al abrir la nota:
            Destroy(gameObject);
        }
    }

    // Método público opcional para cerrar (no es obligatorio si el UI tiene su propio botón)
    public void CloseNote()
    {
        if (PaperNoteUI.Instance != null)
            PaperNoteUI.Instance.Close();
    }
}
