using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SoundEffectManager : MonoBehaviour
{
    public static SoundEffectManager Instance;

    private AudioSource audioSource;
    private AudioSource randomPitchAudioSource;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private float defaultVolume = 1f;
    private SoundEffectLibrary soundEffectLibrary;

    private const string PlayerPrefKey = "SFXVolume";

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            AudioSource[] audioSources = GetComponents<AudioSource>();
            if (audioSources.Length == 0)
            {
                // Añade uno si no hay ninguno (opcional)
                audioSource = gameObject.AddComponent<AudioSource>();
                randomPitchAudioSource = audioSource;
            }
            else if (audioSources.Length == 1)
            {
                audioSource = audioSources[0];
                randomPitchAudioSource = audioSources[0];
            }
            else
            {
                audioSource = audioSources[0];
                randomPitchAudioSource = audioSources[1];
            }

            soundEffectLibrary = GetComponent<SoundEffectLibrary>();
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        float saved = PlayerPrefs.HasKey(PlayerPrefKey) ? PlayerPrefs.GetFloat(PlayerPrefKey) : defaultVolume;
        SetVolume(saved);

        if (sfxSlider == null)
        {
            sfxSlider = FindObjectOfType<Slider>();
        }

        if (sfxSlider != null)
        {
            sfxSlider.value = audioSource != null ? audioSource.volume : saved;
            sfxSlider.onValueChanged.AddListener(OnValueChanged);
        }
        else
        {
            Debug.LogWarning("SoundEffectManager: No se encontró Slider para SFX. Puedes asignarlo desde el inspector.");
        }
    }

    public void Play(string soundName, bool randomPitch = false)
    {
        if (soundEffectLibrary == null)
        {
            Debug.LogWarning("SoundEffectManager: soundEffectLibrary es null. Asegúrate de que el componente esté en el mismo GameObject.");
            return;
        }

        AudioClip audioClip = soundEffectLibrary.GetRandomClip(soundName);
        if (audioClip != null)
        {
            if (randomPitch && randomPitchAudioSource != null)
            {
                randomPitchAudioSource.pitch = Random.Range(1f, 1.5f);
                randomPitchAudioSource.PlayOneShot(audioClip);
            }
            else if (audioSource != null)
            {
                audioSource.PlayOneShot(audioClip);
            }
        }
        else
        {
            Debug.LogWarning($"SoundEffectManager: No se encontró clip para '{soundName}'");
        }
    }

    public void SetVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);
        if (audioSource != null) audioSource.volume = volume;
        if (randomPitchAudioSource != null) randomPitchAudioSource.volume = volume;

        PlayerPrefs.SetFloat(PlayerPrefKey, volume);
        PlayerPrefs.Save();
    }

    void OnValueChanged(float volume)
    {
        SetVolume(volume);
    }

    void OnDestroy()
    {
        if (sfxSlider != null)
        {
            sfxSlider.onValueChanged.RemoveListener(OnValueChanged);
        }
        if (Instance == this) Instance = null;
    }
}