using UnityEngine;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private KeyCode pauseKey = KeyCode.Escape;

    [SerializeField] private GameObject             pauseMenuUI;
    [SerializeField] private string                 gameboyTag = "GameBoy_bg";
    [SerializeField] private GameboySelection       gameboySelection;
    [SerializeField] private IntroductionController introductionController;

    private bool _isPaused;

    [Header("Inventory Settings")]
    [SerializeField] private GameObject[] Cases;

    [SerializeField] private PlayerInventory playerInventory;

    private void Start()
    {
        if (introductionController != null)
            introductionController.gameObject.SetActive(true);
        pauseMenuUI.SetActive(false);
    }

    private void Update()
    {
        // Si l'introduction n'est pas terminée, on ne peut pas mettre en pause
        if (introductionController != null && !introductionController.IsFinished) return;

        // Vérifie si la touche pause est pressée
        if (!Input.GetKeyDown(pauseKey)) return;

        // Vérifie si un objet avec le tag GameBoy_bg existe
        var gameboy = GameObject.FindGameObjectWithTag(gameboyTag);

        // Si aucun GameBoy n'est trouvé, on peut mettre en pause
        if (gameboy != null || gameboySelection.enabled == false)
        {
            TogglePause();
        }
    }

    private void TogglePause()
    {
        _isPaused = !_isPaused;
        pauseMenuUI.SetActive(_isPaused);
        Time.timeScale = _isPaused ? 0f : 1f;

        CursorLockManager.SetCursorLock(!_isPaused);

        SetInv();
    }

    private void SetInv()
    {
        //clear all cases
        foreach (var @case in Cases)
        {
            @case.transform.GetChild(0).GetComponent<Image>().enabled = false;
        }

        for (var i = 0; i < playerInventory.Items.Count; i++)
        {
            if (playerInventory.Items[i].Icon == null) continue;

            Cases[i].transform.GetChild(0).GetComponent<Image>().sprite  = playerInventory.Items[i].Icon;
            Cases[i].transform.GetChild(0).GetComponent<Image>().enabled = true;
        }
    }
}