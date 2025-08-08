using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.AI;

public class CreatureController : MonoBehaviour, IDamageable
{
    [Header("Footprints")]
    [SerializeField] private GameObject LeftFootprintPrefab;

    [SerializeField]  private GameObject RightFootprintPrefab;
    [SerializeField]  private Transform  LeftFeetTransform;
    [SerializeField]  private Transform  RightFeetTransform;
    [HideInInspector] public  Transform  NightIndicatorTransform;


    [Header("Comportement")]
    public float maxHealth = 150f;

    public float     speed                    = 3.5f;
    public float     walkDistance             = 50f;
    public float     attackDistance           = 2.5f;
    public float     roarDistance             = 20f;
    public float     waitingIdleTimeMax       = 5f;
    public int       nbCreepCycles            = 1;
    public float     timeBeforeSurpriseAttack = 3.0f;
    public Transform player;
    public AudioClip roarSound, walkSound, deathSound, attackSound, damageSound;

    [Header("Références")]
    public Animator animator;

    public NavMeshAgent agent;
    public AudioSource  audioSource;

    private float _currentHealth;
    private bool  _isDead;

    [SerializeField] private float dist;
    private                  bool  _lockroar;
    private                  bool  _firstRoar;
    public event System.Action     OnDeath;
    private Camera                 _playerCamera;
    private float                  _waitingIdleTime;


    //JAI PAS COMPRIS TOUT CA JAVOUE
    private bool  _canMakeSurpriseAttack     = false;
    private float _surpriseTriggerTime       = float.MaxValue;
    private bool  _isSurpriseAttackTriggered = false;

    private bool _wasVisibleLastFrame = false;

    private bool _isRespawning;

    private void Start()
    {
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player").transform;
        if (animator == null)
            animator = GetComponent<Animator>();
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        agent.speed      = speed;
        _currentHealth   = maxHealth;
        _waitingIdleTime = waitingIdleTimeMax;
        var brain = FindFirstObjectByType<CinemachineBrain>();
        if (brain == null)
        {
            Debug.LogError("CinemachineBrain not found in the scene.");
            return;
        }

        _playerCamera = brain.OutputCamera;
    }

    private void Update()
    {
        // Mort
        if (_isDead) return;
        if (_currentHealth <= 0)
        {
            Die();
            return;
        }

        dist = Vector3.Distance(transform.position, player.position);
        var currentlyVisible = IsVisible();

        if (HandleRoar(currentlyVisible)) return;
        if (HandleWalk(currentlyVisible)) return;
        if (HandleIdle(currentlyVisible)) return;

        // Ne respawn que si on n'est pas déjà en train de respawn
        if (!_isRespawning)
        {
            HandleRespawn();
        }
    }

    private bool HandleAttack()
    {
        if (!(dist <= attackDistance)) return false;

        agent.isStopped = true;
        animator.SetTrigger("Attack_Action");
        return true;
    }

    private bool HandleRoar(bool isVisible)
    {
        var handled = false;
        if (_lockroar && !isVisible)
        {
            handled = true;
        }
        else if (!_firstRoar)
        {
            StartCoroutine(LockRoar(false));
            agent.isStopped = true;
            Debug.Log("Roar");
            animator.SetTrigger("Roar_Action");
            _firstRoar = true;
            handled    = true;
        }

        return handled;
    }

    private bool HandleWalk(bool isVisible)
    {
        if (_lockroar || isVisible || !(_waitingIdleTime > 0)) return false;

        if (agent.isOnNavMesh)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }

        animator.SetTrigger("Walk_Action");
        return true;
    }

    private bool HandleIdle(bool isVisible)
    {
        if (_lockroar || !isVisible || !(_waitingIdleTime > 0f)) return false;

        agent.isStopped  =  true;
        _waitingIdleTime -= Time.deltaTime * 5f;
        // Debug.Log("Idle");
        animator.SetTrigger("CreepIdle");

        return true;
    }

    private void HandleRespawn()
    {
        if (_isRespawning) return;

        _isRespawning = true;
        Debug.Log("Respawn");
        StartCoroutine(LockRoar(true));
        agent.isStopped = true;
        animator.SetTrigger("Roar_Action");
    }

    private bool IsVisible()
    {
        LayerMask layerMask = LayerMask.GetMask("Creature");
        return
            Physics.Raycast(_playerCamera.transform.position, _playerCamera.transform.forward, out var hit, 25f,
                            layerMask)
            && hit.collider.gameObject.CompareTag("FollowingCreature");
    }

    private IEnumerator LockRoar(bool thenTp)
    {
        _lockroar = false;
        yield return new WaitForSeconds(4.8f);
        _lockroar = false;
        if (!thenTp) yield break;

        Respawn();
        _isRespawning = false;
    }

    private void Respawn()
    {
        OnDeath?.Invoke();
        Destroy(gameObject);
    }

    public void Despawn()
    {
        StartCoroutine(LockRoar(true));
        agent.isStopped = true;
        animator.SetTrigger("Roar_Action");
        Destroy(gameObject);
    }

    private void TakeDamageCreature(float amount)
    {
        if (_isDead) return;
        _currentHealth -= amount;
        PlaySound(damageSound);
        if (_currentHealth <= 0) Die();
    }

    public void TakeDamage(int amount)
    {
        TakeDamageCreature(amount);
    }

    private void Die()
    {
        _isDead         = true;
        agent.isStopped = true;
        animator.SetTrigger("Death_Action");
        // Optionnel : Destroy(gameObject, 5f);
        OnDeath?.Invoke();
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip == null || audioSource == null) return;

        audioSource.pitch = UnityEngine.Random.Range(0.9f, 1.1f);
        audioSource.PlayOneShot(clip);
    }

    public void PlayRoarSound()
    {
        Debug.Log("RoarSound");
        PlaySound(roarSound);
    }

    public void PlayWalkSound(string feet)
    {
        GameObject footprintGameObject = null;

        var rotationY = transform.rotation.eulerAngles.y;
        switch (feet)
        {
            case "left":
                footprintGameObject = Instantiate(LeftFootprintPrefab, LeftFeetTransform.position, Quaternion.identity);

                footprintGameObject.transform.localRotation = Quaternion.Euler(90f, 90f + rotationY, 90f);
                break;
            case "right":
                footprintGameObject =
                    Instantiate(RightFootprintPrefab, RightFeetTransform.position, Quaternion.identity);

                footprintGameObject.transform.localRotation = Quaternion.Euler(-90f, 90f + rotationY, 90f);
                break;
        }

        if (footprintGameObject != null)
        {
            footprintGameObject.transform.SetParent(NightIndicatorTransform);
            footprintGameObject.GetComponent<CreatureFootprintBehaviour>().IsActive = true;
        }

        PlaySound(walkSound);
    }

    public void PlayDeathSound()
    {
        PlaySound(deathSound);
        audioSource.PlayOneShot(deathSound);
    }

    public void PlayAttackSound()
    {
        PlaySound(attackSound);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        Debug.Log("La créature a touché le joueur ! Game Over...");
        var playerDeath = collision.gameObject.GetComponent<PlayerDeathManager>();
        if (playerDeath != null)
        {
            playerDeath.OnPlayerDeath();
        }
    }
}