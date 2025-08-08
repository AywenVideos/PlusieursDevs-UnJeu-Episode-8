using UnityEngine;
using UnityEngine.UI;

public class SettingsButton : MonoBehaviour
{
    private Button              _button;
    private GameSettingsManager _settingsManager;

    private void Start()
    {
        _button          = GetComponent<Button>();
        _settingsManager = FindFirstObjectByType<GameSettingsManager>();

        if (_button != null && _settingsManager != null)
        {
            _button.onClick.AddListener(OnSettingsButtonClick);
        }
        else
        {
            Debug.LogError("SettingsButton: Button ou GameSettingsManager non trouvé !");
        }
    }

    private void OnSettingsButtonClick()
    {
        if (_settingsManager != null)
        {
            _settingsManager.ToggleSettingsMenu(true);
        }
    }

    private void OnDestroy()
    {
        if (_button != null)
        {
            _button.onClick.RemoveListener(OnSettingsButtonClick);
        }
    }
}