using System.Collections;
using TMPro;
using UnityEngine;

public class DialogueSystem : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private CanvasGroup DialogueGroup;
    [SerializeField] private TextMeshProUGUI DialogueText;
    [SerializeField] private TextMeshProUGUI NameText;
    [SerializeField] private CanvasGroup SkipButton;
    [SerializeField] private AudioSource TextTypingSource;

    [Header("Settings")]
    [SerializeField] private float TextSpeed;
    [SerializeField] private KeyCode SkipKey;
    [SerializeField] private float TypingVolume;

    public bool isPlayingDialogue;
    
    [SerializeField] private DialogueObject currentDialogue;
    [SerializeField] private DialogueObject CassieDialogue;
    [SerializeField] private DialogueObject MaxDialogue;
    [SerializeField] private GameObject     MaxDialogueObject;

    private int _index;
    [SerializeField] private ExitDoor exitdoor;

    public void PlayDialogue(DialogueObject dialogue,out bool success)
    {
        if (isPlayingDialogue)
        {
            success = false;
            return;
        }

        success = true;
        isPlayingDialogue = true;
        StartDialogue(dialogue);
    }

    private void StartDialogue(DialogueObject dialogue)
    {
        _index = 0;
        currentDialogue = dialogue;
        DialogueText.text = string.Empty;
        DialogueText.color = dialogue.Replicas[_index].color;
        NameText.text = dialogue.Replicas[_index].Character;
        StartCoroutine(TypeLine());
    }

    private void NextLine()
    {
        if(_index < (currentDialogue.Replicas.Length - 1))
        {
            _index++;
            DialogueText.text = string.Empty;
            DialogueText.color = currentDialogue.Replicas[_index].color;
            NameText.text = currentDialogue.Replicas[_index].Character;
            StartCoroutine(TypeLine());
        }
        else
        {
            isPlayingDialogue = false;
            Debug.Log("Dialogue Ended");

            if(currentDialogue.EventTriggeredAtEndDiscussion != null) {
                currentDialogue.EventTriggeredAtEndDiscussion.Invoke(null);
            }
        }
    }

    private IEnumerator TypeLine()
    {
        foreach(var c in currentDialogue.Replicas[_index].Line.ToCharArray())
        {
            var soundEffect = currentDialogue.Replicas[_index].Sound;
            TextTypingSource.pitch = Random.Range(0.9f,1.1f);
            TextTypingSource.PlayOneShot(soundEffect, TypingVolume);
            DialogueText.text += c;
            yield return new WaitForSeconds(TextSpeed);
        }
    }

    private void ChangeDialogueGroupAlpha()
    {
        DialogueGroup.alpha = isPlayingDialogue ? 
            Mathf.Lerp(DialogueGroup.alpha, 1.0f, Time.deltaTime * 7.5f) 
            : Mathf.Lerp(DialogueGroup.alpha, 0.0f, Time.deltaTime * 15);
    }

    private void Update()
    {
        ChangeDialogueGroupAlpha();

        if(currentDialogue != null)
        {
            SkipButton.alpha = Mathf.Lerp(SkipButton.alpha, DialogueText.text == currentDialogue.Replicas[_index].Line ? 1.0f : 0.0f, Time.deltaTime * 7.5f);
        }


        if (!isPlayingDialogue || !Input.GetKeyDown(SkipKey)) return;
        
        if (DialogueText.text == currentDialogue.Replicas[_index].Line)
        {
            NextLine();
        }
        else
        {
            StopAllCoroutines();
            DialogueText.text = currentDialogue.Replicas[_index].Line;
        }
    }
}
