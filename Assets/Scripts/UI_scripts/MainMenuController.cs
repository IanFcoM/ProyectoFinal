using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public string newGameSceneName = "GameScene";
    public string continueSceneName = "GameScene";

    public Button newGameButton;
    public Button continueButton;

    void Start()
    {
        // Asignar listeners si no están asignados desde el inspector
        if (newGameButton != null) newGameButton.onClick.AddListener(OnNewGamePressed);
        if (continueButton != null) continueButton.onClick.AddListener(OnContinuePressed);

        RefreshContinueButton();
    }

    void RefreshContinueButton()
    {
        bool has = false;
        try
        {
            has = SaveSystemSQLite.HasSave();
        }
        catch (System.Exception ex)
        {
            Debug.LogError("[MainMenuController] Error comprobando HasSave(): " + ex);
        }

        if (continueButton != null)
        {
            continueButton.interactable = has;
        }

        Debug.Log("[MainMenuController] HasSave() = " + has);
    }

    public void OnNewGamePressed()
    {
        // Borra el save anterior
        SaveSystemSQLite.DeleteSave();
        Debug.Log("[MainMenuController] Nueva partida: save eliminado (si existía).");

        if (string.IsNullOrEmpty(newGameSceneName))
        {
            Debug.LogError("[MainMenuController] newGameSceneName no está asignado.");
            return;
        }

        SceneManager.LoadScene(newGameSceneName);
    }

    public void OnContinuePressed()
    {
        if (!SaveSystemSQLite.HasSave())
        {
            Debug.LogWarning("[MainMenuController] No hay partida guardada para continuar.");
            return;
        }

        if (string.IsNullOrEmpty(continueSceneName))
        {
            Debug.LogError("[MainMenuController] continueSceneName no está asignado.");
            return;
        }

        SceneManager.LoadScene(continueSceneName);
    }

    private void OnDestroy()
    {
        // Limpia los listeners que fueron añadadidos
        if (newGameButton != null) newGameButton.onClick.RemoveListener(OnNewGamePressed);
        if (continueButton != null) continueButton.onClick.RemoveListener(OnContinuePressed);
    }
}
