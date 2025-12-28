using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    [SerializeField] private float mvmtSpeed = 5f;
    private Rigidbody2D rigBod;
    private Vector2 mvmtInput;
    private Animator animator;
    private bool playingFootsteps = false;
    [SerializeField] public float footstepSpeed = 0.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created 

    void Start()
    {

        rigBod = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

    }

    // Update is called once per frame 

    void Update()
    {
        if (PauseController.IsGamePaused)
        {
            rigBod.linearVelocity = Vector2.zero; //Detiene el movimiento si el juego se pausa
            animator.SetBool("isWalking", false);
            StopFootsteps();
            return;
        }
        rigBod.linearVelocity = mvmtInput * mvmtSpeed;
        animator.SetBool("isWalking", rigBod.linearVelocity.magnitude > 0);

        if(rigBod.linearVelocity.magnitude > 0 && !playingFootsteps)
        {
            StartFootsteps();
        }
        else if(rigBod.linearVelocity.magnitude == 0)
        {
            StopFootsteps();
        }
    }

    public void Move(InputAction.CallbackContext context)
    {

        if (context.canceled)
        {
            animator.SetBool("isWalking", false);
            animator.SetFloat("LastInputX", mvmtInput.x);
            animator.SetFloat("LastInputY", mvmtInput.y);
        }

        mvmtInput = context.ReadValue<Vector2>();
        animator.SetFloat("InputX", mvmtInput.x);
        animator.SetFloat("InputY", mvmtInput.y);
    }

    void StartFootsteps()
    {
        playingFootsteps = true;
        InvokeRepeating(nameof(PlayFootstep), 0f, footstepSpeed);
    }

    void StopFootsteps()
    {
        playingFootsteps = false;
        CancelInvoke(nameof(PlayFootstep));
    }

    // en PlayerMovement.cs
    void PlayFootstep()
    {
        // Comprueba que el manager existe y está listo
        if (SoundEffectManager.Instance == null) return;

        // Llamada no estática (usa la API pública)
        SoundEffectManager.Instance.Play("footstep", true);
    }
}

