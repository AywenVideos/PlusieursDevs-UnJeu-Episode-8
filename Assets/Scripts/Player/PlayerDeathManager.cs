using UnityEngine;

public class PlayerDeathManager : MonoBehaviour
{
    public void OnPlayerDeath()
    {
        Debug.Log("PlayerDeathManager: Le joueur est mort !");

        // Désactiver les contrôles du joueur
        var playerMovement = GetComponent<PlayerMouvement>();
        if (playerMovement != null)
            playerMovement.enabled = false;

        // Quitter le jeu
        #if UNITY_EDITOR
        Debug.Log("Tentative de fermeture du jeu dans l'éditeur");
        UnityEditor.EditorApplication.Exit(0);
        Debug.Log("Après la tentative de fermeture");
        #else
            Application.Quit();
        #endif
    }
}