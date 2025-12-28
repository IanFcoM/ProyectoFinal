using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    public bool isInRange;
    public KeyCode interactKey = KeyCode.E;
    public UnityEvent interactAction;

    void Update()
    {
        if (isInRange)
        {
            if (Input.GetKeyDown(interactKey))
            {
                interactAction?.Invoke();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isInRange = true;

            // Mostrar el botón de interacción a través del PlayerManager actual
            if (PlayerManager.Instance != null)
                PlayerManager.Instance.ShowInteractButton(this);

            Debug.Log("Jugador en el rango: " + gameObject.name);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isInRange = false;

            // Ocultar el botón de interacción a través del PlayerManager actual
            if (PlayerManager.Instance != null)
                PlayerManager.Instance.HideInteractButton(this);

            Debug.Log("Jugador fuera del rango: " + gameObject.name);
        }
    }
}