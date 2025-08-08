using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance;

    [Header("Audio Settings")]
    [SerializeField] private Slider musicMuteToggle;

    [SerializeField] private Toggle soundfxMuteToggle;
    [SerializeField] private string musicMutedKey   = "MusicMuted";
    [SerializeField] private string soundfxMutedKey = "SoundfxMuted";

    [SerializeField] private AudioSource CreepyAS;

    private readonly List<AudioSource> _musicAudioSources   = new();
    private readonly List<AudioSource> _soundfxAudioSources = new();

    [Header("Camera Settings")]
    [SerializeField] private Camera mainCamera;

    [SerializeField] private CameraController cameraController;

    [SerializeField] private Slider fovSlider;
    [SerializeField] private string fovKey = "CameraFOV";
    [SerializeField] private float  minFOV = 40f;
    [SerializeField] private float  maxFOV = 90f;
    [SerializeField] private Slider mouseSensitivitySlider;
    [SerializeField] private string mouseSensitivityKey = "MouseSensitivity";
    [SerializeField] private float  minSensitivity      = 0.1f;
    [SerializeField] private float  maxSensitivity      = 5f;

    [Header("Menu Settings")]
    [SerializeField] private GameObject settingsMenu;

    private void Awake()
    {
        FindAudioSources();

        if (Instance == null)
        {
            Instance = this;
        }
    }

    private void Start()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (cameraController == null)
        {
            cameraController = FindFirstObjectByType<CameraController>();
        }

        LoadSettings();
        InitializeUIElements();
    }

    private void FindAudioSources()
    {
        var allAudioSources = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        foreach (var audioSource in allAudioSources)
        {
            if (audioSource.outputAudioMixerGroup == null) continue;

            switch (audioSource.outputAudioMixerGroup.name)
            {
                case "Music":
                    _musicAudioSources.Add(audioSource);
                    break;
                case "SoundEffects":
                    _soundfxAudioSources.Add(audioSource);
                    break;
            }
        }
    }

    private void InitializeUIElements()
    {
        if (musicMuteToggle != null)
        {
            var musicVal = PlayerPrefs.GetFloat(musicMutedKey, 0.1f);
            musicMuteToggle.value = musicVal;
            musicMuteToggle.onValueChanged.AddListener(ToggleMusicMute);
        }

        if (soundfxMuteToggle != null)
        {
            var isMuted = PlayerPrefs.GetInt(soundfxMutedKey, 0) == 1;
            soundfxMuteToggle.isOn = !isMuted;
            soundfxMuteToggle.onValueChanged.AddListener(ToggleSoundFXMute);
        }

        if (fovSlider != null)
        {
            fovSlider.minValue = minFOV;
            fovSlider.maxValue = maxFOV;
            fovSlider.value    = PlayerPrefs.GetFloat(fovKey, 60f);
            fovSlider.onValueChanged.AddListener(SetCameraFOV);
        }

        if (mouseSensitivitySlider == null) return;
        
        mouseSensitivitySlider.minValue = minSensitivity;
        mouseSensitivitySlider.maxValue = maxSensitivity;
        mouseSensitivitySlider.value    = PlayerPrefs.GetFloat(mouseSensitivityKey, 1f);
        mouseSensitivitySlider.onValueChanged.AddListener(SetMouseSensitivity);
    }

    private void ToggleMusicMute(float value)
    {
        foreach (var audioSource in _musicAudioSources)
        {
            audioSource.volume = value;
        }

        if (CreepyAS != null)
        {
            CreepyAS.volume = value;
        }

        PlayerPrefs.SetFloat(musicMutedKey, value);
        PlayerPrefs.Save();
    }

    private void ToggleSoundFXMute(bool isOn)
    {
        var isMuted = !isOn;
        foreach (var audioSource in _soundfxAudioSources)
        {
            audioSource.enabled = !isMuted;
        }

        PlayerPrefs.SetInt(soundfxMutedKey, isMuted ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void SetCameraFOV(float fov)
    {
        if (mainCamera == null) return;

        cameraController.Fov = fov;
        PlayerPrefs.SetFloat(fovKey, fov);
        PlayerPrefs.Save();
    }

    public float GetFov()
    {
        return cameraController.Fov;
    }

    public void SetCameraFovTmp(float addFOV)
    {
        if (cameraController != null)
        {
            cameraController.Fov += addFOV;
        }
    }

    private void SetMouseSensitivity(float sensitivity)
    {
        if (cameraController != null)
            cameraController.MouseSensitivity = sensitivity;

        PlayerPrefs.SetFloat(mouseSensitivityKey, sensitivity);
        PlayerPrefs.Save();
    }

    private void LoadSettings()
    {
        // Charger et appliquer l'état du mute pour la musique
        var musicMuted = PlayerPrefs.GetInt(musicMutedKey, 0) == 1;
        foreach (var audioSource in _musicAudioSources)
        {
            audioSource.enabled = !musicMuted;
        }

        if (CreepyAS != null)
        {
            CreepyAS.enabled = !musicMuted;
        }

        // Charger et appliquer l'état du mute pour les effets sonores
        var soundFXMuted = PlayerPrefs.GetInt(soundfxMutedKey, 0) == 1;
        foreach (var audioSource in _soundfxAudioSources)
        {
            audioSource.enabled = !soundFXMuted;
        }

        // Charger le FOV
        var fov = PlayerPrefs.GetFloat(fovKey, 60f);
        if (mainCamera != null)
        {
            cameraController.Fov = fov;
        }

        if (fovSlider != null)
        {
            fovSlider.value = fov;
        }

        // Charger la sensibilité de la souris
        var sensitivity = PlayerPrefs.GetFloat(mouseSensitivityKey, 1f);
        if (cameraController != null)
        {
            cameraController.MouseSensitivity = sensitivity;
        }

        if (mouseSensitivitySlider != null)
        {
            mouseSensitivitySlider.value = sensitivity;
        }
    }

    public void ToggleSettingsMenu(bool isOpen)
    {
        if (settingsMenu == null) return;
        
        settingsMenu.SetActive(isOpen);
        if (cameraController != null)
        {
            cameraController.LockCamera(!isOpen);
        }
    }

    private static void SaveAllSettings()
    {
        PlayerPrefs.Save();
    }

    private void OnApplicationQuit()
    {
        SaveAllSettings();
    }
}