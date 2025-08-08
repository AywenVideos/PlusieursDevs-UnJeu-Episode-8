using UnityEngine;
using System.Collections;
using System.Linq;

public class BananaController : MonoBehaviour
{
    [Header("Banana Settings")]
    [SerializeField] private float speedBoost = 2f;

    [SerializeField] private float     boostDuration = 15f;
    [SerializeField] private float     holdToEatTime = 3f;
    [SerializeField] private AudioClip eatSound;
    [SerializeField] private Animator  animator;
    [SerializeField] private Camera    mainCamera;
    [SerializeField] private float     fovBoost = 15f;

    [SerializeField] private bool      isEating;
    [SerializeField] private bool      isEquipped;
    [SerializeField] private bool      isBoostActive;
    [SerializeField] private Coroutine boostCoroutine;
    [SerializeField] private float     holdTimer;
    [SerializeField] private float     originalFov;
    [SerializeField] private bool      hasPlayedEatSound;
    [SerializeField] private float     eatSoundTimer;

    [SerializeField] private float        originalWalk;
    [SerializeField] private float        originalSprint;
    [SerializeField] private float        originalCrouch;
    [SerializeField] private float        camOriginalFov;
    [SerializeField] private MeshRenderer mesh;

    private void Start()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
        if (mainCamera == null)
            mainCamera = Camera.main;
        if (mainCamera != null)
            originalFov = mainCamera.fieldOfView;
        enabled = false; // Désactivé tant que l'item n'est pas dans la main

        var player = FindFirstObjectByType<PlayerMouvement>();

        originalWalk   = player.WalkSpeed;
        originalSprint = player.SprintSpeed;
        originalCrouch = player.CrouchSpeed;
        camOriginalFov = mainCamera != null ? SettingsManager.Instance.GetFov() : 60f;
    }

    private void Update()
    {
        if (!isEquipped || isBoostActive) return;

        if (Input.GetMouseButton(0) && !isBoostActive)
        {
            holdTimer += Time.deltaTime;

            // Gestion du son en boucle
            if (eatSound != null)
            {
                eatSoundTimer -= Time.deltaTime;
                if (eatSoundTimer <= 0f)
                {
                    AudioSource.PlayClipAtPoint(eatSound, transform.position);
                    eatSoundTimer = eatSound.length;
                }
            }

            // Animation une seule fois au début
            if (!hasPlayedEatSound)
            {
                //if (animator != null)
                //animator.SetTrigger("Eat");
                hasPlayedEatSound = true;
            }

            isEating = true;
            if (animator != null)
                animator.SetTrigger("Eat");

            if (holdTimer >= holdToEatTime)
            {
                StartCoroutine(EatBanana());
            }
        }
        else
        {
            holdTimer         = 0f;
            hasPlayedEatSound = false;
            eatSoundTimer     = 0f;
            isEating          = false;
            if (animator != null)
                animator.SetTrigger("EatEnd");
        }
    }

    private IEnumerator EatBanana()
    {
        // Attendre la fin de l'animation (ajuste la durée selon ton anim)
        yield return new WaitForSeconds(0f);

        // Animation de fin de manger
        if (animator != null)
            animator.SetTrigger("EatEnd");

        // Appliquer le boost
        var player = FindFirstObjectByType<PlayerMouvement>();
        if (player == null) yield break;
        
        if (boostCoroutine != null)
            StopCoroutine(boostCoroutine);
        boostCoroutine = StartCoroutine(ApplySpeedBoost(player));
    }

    private IEnumerator ApplySpeedBoost(PlayerMouvement player)
    {
        isEating          = false;
        holdTimer         = 0f;
        hasPlayedEatSound = false;

        isBoostActive      =  true;
        mesh.enabled       =  false;
        player.WalkSpeed   *= speedBoost;
        player.SprintSpeed *= speedBoost;
        player.CrouchSpeed *= speedBoost;
        SettingsManager.Instance.SetCameraFovTmp(fovBoost);
        PlayerInventory.Instance.SelectItem(0);

        // Notifier le BananaSpawn qu'une banane a été ramassée
        //FindFirstObjectByType<BananaSpawn>()?.OnBananaPickedUp();

        foreach (var item in PlayerInventory.Instance.Items.Where(item => item.Name == "Banana"))
        {
            PlayerInventory.Instance.Items.Remove(item);
            break;
        }

        yield return new WaitForSeconds(boostDuration);

        player.WalkSpeed   = originalWalk;
        player.SprintSpeed = originalSprint;
        player.CrouchSpeed = originalCrouch;
        SettingsManager.Instance.SetCameraFovTmp(originalFov);


        Destroy(gameObject);
        isBoostActive = false;
    }

    // Appelé par l'inventaire quand l'item est sélectionné
    public void OnEquip()
    {
        isEquipped = true;
        enabled    = true;
    }

    // Appelé par l'inventaire quand l'item est déséquipé
    public void OnUnEquip()
    {
        isEquipped        = false;
        enabled           = false;
        holdTimer         = 0f;
        hasPlayedEatSound = false;
        if (mainCamera != null)
            mainCamera.fieldOfView = originalFov;
        isBoostActive = false;
    }
}