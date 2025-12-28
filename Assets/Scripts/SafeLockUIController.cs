using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SafeLockUIController : MonoBehaviour
{
    [Header("References")]
    public Text displayText;                // Text UI que muestra los dígitos introducidos (ej: "02_")
    public Button[] digitButtons;           // botones 0..9 (assign en inspector)
    public Button openButton;               // botón "Abrir"
    public Button backspaceButton;          // boton borrar
    public Button clearButton;              // boton limpiar
    public Button cancelButton;             // cancelar (cierra keypad)
    public GameObject errorPopup;           // pequeño popup "código erróneo"
    public float errorDisplayTime = 1.5f;

    [Header("Integration")]
    public SafeInteractable linkedSafe;     // referencia a la SafeInteractable (arrastrar en inspector)

    string currentInput = "";

    void Awake()
    {
        // hookup listeners
        for (int i = 0; i < digitButtons.Length; i++)
        {
            int d = i; // local copy
            if (digitButtons[i] != null)
                digitButtons[i].onClick.AddListener(() => OnDigitPressed(d));
        }

        if (openButton != null) openButton.onClick.AddListener(OnOpenPressed);
        if (backspaceButton != null) backspaceButton.onClick.AddListener(OnBackspacePressed);
        if (clearButton != null) clearButton.onClick.AddListener(OnClearPressed);
        if (cancelButton != null) cancelButton.onClick.AddListener(OnCancelPressed);

        if (displayText != null) displayText.text = "";
        if (errorPopup != null) errorPopup.SetActive(false);
    }

    void OnEnable()
    {
        // reset input each time se muestra el keypad
        currentInput = "";
        UpdateDisplay();
    }

    void OnDigitPressed(int d)
    {
        // limitar longitud (por ejemplo max 6)
        if (currentInput.Length >= 6) return;
        currentInput += d.ToString();
        UpdateDisplay();
    }

    void OnBackspacePressed()
    {
        if (currentInput.Length > 0)
        {
            currentInput = currentInput.Substring(0, currentInput.Length - 1);
            UpdateDisplay();
        }
    }

    void OnClearPressed()
    {
        currentInput = "";
        UpdateDisplay();
    }

    void OnCancelPressed()
    {
        currentInput = "";
        UpdateDisplay();
        if (linkedSafe != null) linkedSafe.OnKeypadCancelled();
    }

    void OnOpenPressed()
    {
        if (linkedSafe == null) return;

        // comparar como string exacto
        if (currentInput == linkedSafe.correctCode)
        {
            // desbloqueado
            linkedSafe.OnUnlockSucceeded();
        }
        else
        {
            // mostrar popup de error
            if (errorPopup != null) StartCoroutine(ShowError());
            // opcional: limpiar entrada para nuevo intento
            currentInput = "";
            UpdateDisplay();
        }
    }

    IEnumerator ShowError()
    {
        errorPopup.SetActive(true);
        yield return new WaitForSeconds(errorDisplayTime);
        errorPopup.SetActive(false);
    }

    void UpdateDisplay()
    {
        if (displayText != null) displayText.text = currentInput;
    }
}