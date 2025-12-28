/*using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Collider2D))]
public class NPC : MonoBehaviour
{
    public NPCDialogue dialogueData;
    private DialogueController dialogueUI;
    private int dialogueIndex;
    private bool isTyping;
    private bool isDialogueActive;

    private void Start()
    {
        dialogueUI = DialogueController.Instance;
    }

    // Este método será invocado desde el Interactable (UnityEvent) cuando el jugador pulse la tecla estando en rango.
    public void Interact()
    {
        // Validaciones
        if (dialogueData == null) return;

        // Si el juego está pausado y no hay diálogo activo, no iniciar nada.
        if (PauseController.IsGamePaused && !isDialogueActive) return;

        if (isDialogueActive)
        {
            NextLine();
        }
        else
        {
            StartDialogue();
        }
    }

    void StartDialogue()
    {
        isDialogueActive = true;
        dialogueIndex = 0;

        dialogueUI.SetNPCInfo(dialogueData.npcName, dialogueData.npcPortrait);
        dialogueUI.ShowDialogueUI(true);
        PauseController.SetPause(true);

        DisplayCurrentLine();
    }

    void NextLine()
    {
        if (isTyping)
        {
            // Mostrar la línea completa inmediatamente
            StopAllCoroutines();
            dialogueUI.SetDialogueText(dialogueData.dialogueLines[dialogueIndex]);
            isTyping = false;
        }

        //Borrar opciones de dialogos
        dialogueUI.ClearChoices();
        //Verificar si se quiere finalizar el dialogo
        if(dialogueData.endDialogueLines.Length > dialogueIndex && dialogueData.endDialogueLines[dialogueIndex])
        {
            EndDialogue();
            return;
        }
        //Verificar si hay opciones de dialogo para esta línea
        foreach(DialogueChoice dialogueChoice in dialogueData.choices)
        {
            if(dialogueChoice.dialogueIndex == dialogueIndex)
            {
                //Mostrar opciones de dialogo
                DisplayChoices(dialogueChoice);
                return;
            }
        }

        if(++dialogueIndex < dialogueData.dialogueLines.Length)
        {
            //Siguiente línea si existe
            DisplayCurrentLine();
        }
        else
        {
            EndDialogue();
        }
    }

    IEnumerator TypeLine()
    {
        isTyping = true;
        dialogueUI.SetDialogueText("");

        foreach (char letter in dialogueData.dialogueLines[dialogueIndex])
        {
            dialogueUI.SetDialogueText(dialogueUI.dialogueText.text += letter);
            yield return new WaitForSeconds(dialogueData.typingSpeed);
        }

        isTyping = false;

        // Auto-progresión (si está configurada para esa línea)
        if (dialogueData.autoProgressLines != null &&
            dialogueIndex < dialogueData.autoProgressLines.Length &&
            dialogueData.autoProgressLines[dialogueIndex])
        {
            yield return new WaitForSeconds(dialogueData.autoProgressDelay);
            NextLine();
        }
    }

    void DisplayChoices(DialogueChoice choice)
    {
        for(int i = 0; i <choice.choices.Length; i++)
        {
            int nextIndex = choice.nextDialogueIndexes[i];
            dialogueUI.CreateChoiceButton(choice.choices[i], () => ChooseOption(nextIndex));
        }
    }

    void ChooseOption(int nextIndex)
    {
        dialogueIndex = nextIndex;
        dialogueUI.ClearChoices();
        DisplayCurrentLine();
    }

    void DisplayCurrentLine()
    {
        StopAllCoroutines();
        StartCoroutine(TypeLine());
    }

    public void EndDialogue()
    {
        StopAllCoroutines();
        isDialogueActive = false;
        dialogueUI.SetDialogueText("");
        dialogueUI.ShowDialogueUI(false);
        PauseController.SetPause(false);
    }
}*/

using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class NPC : MonoBehaviour
{
    public NPCDialogue dialogueData;
    private DialogueController dialogueUI;
    private int dialogueIndex;
    private bool isTyping;
    private bool isDialogueActive;

    // Flags internos
    private bool waitingForChoice;       // true cuando se muestran opciones y se espera la elección
    private bool awaitingManualClose;    // true cuando hemos llegado al final y esperamos que el jugador cierre manualmente

    private void Start()
    {
        dialogueUI = DialogueController.Instance;
    }

    // Este método será invocado desde el Interactable (UnityEvent) cuando el jugador pulse la tecla estando en rango.
    public void Interact()
    {
        // No avanzar si estamos esperando que el jugador elija una opción
        if (waitingForChoice) return;

        // Si estamos en el estado de espera manual (última línea), no avanzar con E
        if (awaitingManualClose) return;

        // Validaciones
        if (dialogueData == null) return;

        // Si el juego está pausado y no hay diálogo activo, no iniciar nada.
        if (PauseController.IsGamePaused && !isDialogueActive) return;

        if (isDialogueActive)
        {
            NextLine();
        }
        else
        {
            StartDialogue();
        }
    }

    void StartDialogue()
    {
        isDialogueActive = true;
        dialogueIndex = 0;
        waitingForChoice = false;
        awaitingManualClose = false;

        dialogueUI.SetNPCInfo(dialogueData.npcName, dialogueData.npcPortrait);
        dialogueUI.ShowDialogueUI(true);
        PauseController.SetPause(true);

        DisplayCurrentLine();
    }

    void NextLine()
    {
        // Si está escribiendo, mostrar la línea completa
        if (isTyping)
        {
            StopAllCoroutines();
            dialogueUI.SetDialogueText(dialogueData.dialogueLines[dialogueIndex]);
            isTyping = false;
        }

        // Borrar opciones de dialogos (si las hubiera)
        dialogueUI.ClearChoices();
        waitingForChoice = false;

        // Si la línea actual está marcada como "endDialogueLine" -> NO cerrar automáticamente,
        // simplemente quedarnos en esa línea (no avanzamos). El jugador deberá cerrar manualmente.
        if (dialogueData.endDialogueLines != null &&
            dialogueIndex < dialogueData.endDialogueLines.Length &&
            dialogueData.endDialogueLines[dialogueIndex])
        {
            awaitingManualClose = true;
            return;
        }

        // Verificar si hay opciones de dialogo para esta línea
        if (dialogueData.choices != null)
        {
            foreach (DialogueChoice dialogueChoice in dialogueData.choices)
            {
                if (dialogueChoice.dialogueIndex == dialogueIndex)
                {
                    // Mostrar opciones de dialogo
                    DisplayChoices(dialogueChoice);
                    return;
                }
            }
        }

        // Avanzar a la siguiente línea si existe
        if (dialogueIndex + 1 < dialogueData.dialogueLines.Length)
        {
            dialogueIndex++;
            DisplayCurrentLine();
        }
        else
        {
            // Llegamos más allá de la última línea: mantener la UI abierta en la última línea
            awaitingManualClose = true;
            // Asegurarnos de mostrar la última línea (si no estaba ya mostrada)
            dialogueIndex = dialogueData.dialogueLines.Length - 1;
            DisplayCurrentLine();
        }
    }

    IEnumerator TypeLine()
    {
        isTyping = true;
        dialogueUI.SetDialogueText("");

        string line = dialogueData.dialogueLines[dialogueIndex];
        var current = string.Empty;

        for (int i = 0; i < line.Length; i++)
        {
            current += line[i];
            dialogueUI.SetDialogueText(current);
            yield return new WaitForSeconds(dialogueData.typingSpeed);
        }

        isTyping = false;

        // Si la línea está marcada como "endDialogueLine", NO cerrar automáticamente;
        // marcar que esperamos cierre manual y salir.
        if (dialogueData.endDialogueLines != null &&
            dialogueIndex < dialogueData.endDialogueLines.Length &&
            dialogueData.endDialogueLines[dialogueIndex])
        {
            awaitingManualClose = true;
            yield break;
        }

        // Comprobar y mostrar opciones para esta línea (si existen) AL TERMINAR DE ESCRIBIR
        if (dialogueData.choices != null)
        {
            foreach (DialogueChoice dialogueChoice in dialogueData.choices)
            {
                if (dialogueChoice.dialogueIndex == dialogueIndex)
                {
                    DisplayChoices(dialogueChoice);
                    yield break; // mostramos las opciones y esperamos la elección
                }
            }
        }

        // Auto-progresión (si está configurada para esa línea)
        if (dialogueData.autoProgressLines != null &&
            dialogueIndex < dialogueData.autoProgressLines.Length &&
            dialogueData.autoProgressLines[dialogueIndex])
        {
            yield return new WaitForSeconds(dialogueData.autoProgressDelay);
            NextLine();
        }

        // Si no hay auto-progresión ni opciones, el jugador debe pulsar para avanzar.
    }

    void DisplayChoices(DialogueChoice choice)
    {
        // Asegurarse de limpiar antes de crear
        dialogueUI.ClearChoices();

        for (int i = 0; i < choice.choices.Length; i++)
        {
            int nextIndex = choice.nextDialogueIndexes[i]; // capturar en variable local para el closure
            dialogueUI.CreateChoiceButton(choice.choices[i], () => ChooseOption(nextIndex));
        }

        // Marcamos que ahora estamos esperando una elección y no se debe avanzar con E
        waitingForChoice = true;
        awaitingManualClose = false;
    }

    void ChooseOption(int nextIndex)
    {
        waitingForChoice = false;
        awaitingManualClose = false;
        dialogueIndex = nextIndex;
        dialogueUI.ClearChoices();
        DisplayCurrentLine();
    }

    void DisplayCurrentLine()
    {
        StopAllCoroutines();
        StartCoroutine(TypeLine());
    }

    public void EndDialogue()
    {
        StopAllCoroutines();
        isDialogueActive = false;
        waitingForChoice = false;
        awaitingManualClose = false;
        dialogueUI.SetDialogueText("");
        dialogueUI.ShowDialogueUI(false);
        PauseController.SetPause(false);
    }
}
