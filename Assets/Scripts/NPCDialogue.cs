using UnityEngine;

[CreateAssetMenu(fileName = "NewNPCDialogue", menuName = "NPC Dialogue")]
public class NPCDialogue : ScriptableObject
{
    public string npcName;
    public Sprite npcPortrait;
    public string[] dialogueLines;
    public bool[] autoProgressLines; // Continuar dialogo automaticamente
    public bool[] endDialogueLines; //Terminar dialogo
    public float autoProgressDelay = 1.5f;
    public float typingSpeed = 0.05f;
    public AudioClip voiceSound;
    public float voicePitch = 1f;

    public DialogueChoice[] choices;
}

[System.Serializable]

public class DialogueChoice
{
    public int dialogueIndex; //Linea del dialogo en la que salen las opciones
    public string[] choices; //Opciones de respuesta para el jugador
    public int[] nextDialogueIndexes; //Qué desencadenan las decisiones
}
