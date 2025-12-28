using UnityEngine;

public class InteractButtonController : MonoBehaviour
{
    void Awake()
    {
        Debug.Log("[InteractButton] Awake — el botón se ha creado: " + gameObject.name);
    }

    void OnEnable()
    {
        Debug.Log("[InteractButton] OnEnable — el botón está ACTIVO en la escena.");
    }

    void OnDisable()
    {
        Debug.Log("[InteractButton] OnDisable — el botón está DESACTIVADO.");
    }

    void Start()
    {
        Debug.Log("[InteractButton] Start — activoSelf: " + gameObject.activeSelf +
                  ", activeInHierarchy: " + gameObject.activeInHierarchy);
    }

    void Update()
    {
        // Esto te dirá cada vez que pulses E o la tecla que uses, si el botón sigue vivo.
        if (Input.GetKeyDown(KeyCode.I))
        {
            Debug.Log("[InteractButton] Test — sigo vivo en Update.");
        }
    }
}