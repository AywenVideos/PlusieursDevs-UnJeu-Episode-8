using UnityEngine;
using UnityEngine.UI;

public class GameSettingsManager : MonoBehaviour
{
    public static GameSettingsManager Instance { get; private set; }

    [Header("UI Elements")]
    [SerializeField] private GameObject settingsMenu;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;
    [SerializeField] private Toggle muteToggle;
    [SerializeField] private Slider cameraSensitivitySlider;

    [Header("Audio Settings")]
    private float musicVolume = 1f;
    private float sfxVolume = 1f;
    private bool isMuted;

    [Header("Camera Settings")]
    private float cameraSensitivity = 1f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadSettings();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        InitializeUI();
    }

    private void InitializeUI()
    {
        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.value = musicVolume;
            musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
        }

        if (sfxVolumeSlider != null)
        {
            sfxVolumeSlider.value = sfxVolume;
            sfxVolumeSlider.onValueChanged.AddListener(SetSFXVolume);
        }

        if (muteToggle != null)
        {
            muteToggle.isOn = isMuted;
            muteToggle.onValueChanged.AddListener(ToggleMute);
        }

        if (cameraSensitivitySlider != null)
        {
            cameraSensitivitySlider.value = cameraSensitivity;
            cameraSensitivitySlider.onValueChanged.AddListener(SetCameraSensitivity);
        }
    }

    public void ToggleSettingsMenu(bool isOpen)
    {
        if (settingsMenu != null)
        {
            settingsMenu.SetActive(isOpen);
        }
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = volume;
        // Implémenter la logique pour ajuster le volume de la musique
        SaveSettings();
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = volume;
        // Implémenter la logique pour ajuster le volume des effets sonores
        SaveSettings();
    }

    public void ToggleMute(bool isMuted)
    {
        this.isMuted = isMuted;
        // Implémenter la logique pour couper/activer le son
        SaveSettings();
    }

    public void SetCameraSensitivity(float sensitivity)
    {
        cameraSensitivity = sensitivity;
        // Implémenter la logique pour ajuster la sensibilité de la caméra
        SaveSettings();
    }

    private void SaveSettings()
    {
        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
        PlayerPrefs.SetInt("IsMuted", isMuted ? 1 : 0);
        PlayerPrefs.SetFloat("CameraSensitivity", cameraSensitivity);
        PlayerPrefs.Save();
    }

    private void LoadSettings()
    {
        musicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
        isMuted = PlayerPrefs.GetInt("IsMuted", 0) == 1;
        cameraSensitivity = PlayerPrefs.GetFloat("CameraSensitivity", 1f);
    }

    public float GetCameraSensitivity()
    {
        return cameraSensitivity;
    }
}