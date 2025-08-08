using System;
using System.Collections;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class LunchGBDialog : Interactable
{
    [SerializeField] private DialogueSystem dialogueSystem;
    [SerializeField] private DialogueObject dialogue;

    WebCamTexture webCamTexture;

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool SystemParametersInfo(int uAction, int uParam, string lpvParam, int fuWinIni);

    const int SPI_SETDESKWALLPAPER = 20;
    const int SPIF_UPDATEINIFILE = 0x01;
    const int SPIF_SENDWININICHANGE = 0x02;

    public override void Interact(Interaction interaction, PlayerInteraction playerInteraction)
    {
        base.Interact(interaction, playerInteraction);

        dialogueSystem.PlayDialogue(dialogue, out bool _);
        StartCoroutine(LunchGB());
    }

    IEnumerator LunchGB()
    {
        while (dialogueSystem.isPlayingDialogue) {
            yield return null;
        }

        print("Start GB");
        // Démarer le jeu game boy
        Application.OpenURL("https://valmontechno.github.io/SummerPinesGB/build/web/index.html");

#if UNITY_EDITOR
        //EditorApplication.ExitPlaymode();
        EditorApplication.Exit(0);
#else
        Application.Quit();
#endif
    }
}
