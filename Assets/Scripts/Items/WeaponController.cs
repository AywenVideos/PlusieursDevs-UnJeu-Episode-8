using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [Header("Weapon Settings")]
    [SerializeField] private float attackCooldown = 0.5f;

    [SerializeField] private float      attackRange = 2f;
    [SerializeField] private int        damage      = 25;
    [SerializeField] private LayerMask  hitLayers;
    [SerializeField] private AudioClip  attackSound;
    [SerializeField] private GameObject attackEffect;

    [SerializeField] private float    lastAttackTime;
    
    private                  bool     _isEquipped;
    private                  Animator _animator;

    private void Start()
    {
        _animator = GetComponent<Animator>();
        // Désactiver le script au démarrage
        enabled = false;
    }

    private void Update()
    {
        // Vérifier si le clic droit est pressé et si le cooldown est terminé
        if (Input.GetMouseButtonDown(1) && Time.time >= lastAttackTime + attackCooldown)
        {
            Attack();
        }
    }

    private void Attack()
    {
        lastAttackTime = Time.time;

        // Jouer l'animation d'attaque si un animator est présent
        if (_animator != null)
        {
            _animator.SetTrigger("Attack");
        }

        // Jouer le son d'attaque
        if (attackSound != null)
        {
            AudioSource.PlayClipAtPoint(attackSound, transform.position);
        }

        // Créer l'effet d'attaque si présent
        if (attackEffect != null)
        {
            Instantiate(attackEffect, transform.position, transform.rotation);
        }

        // Vérifier les objets touchés
        var hits = Physics.SphereCastAll(transform.position, 0.5f, transform.forward, attackRange, hitLayers);
        foreach (var hit in hits)
        {
            // Vérifier si l'objet touché a un composant de dégâts
            var damageable = hit.collider.GetComponent<IDamageable>();
            damageable?.TakeDamage(damage);
        }
    }

    // Méthode appelée quand l'item est équipé
    public void OnEquip()
    {
        _isEquipped = true;
        enabled    = true;
    }

    // Méthode appelée quand l'item est déséquipé
    public void OnUnEquip()
    {
        _isEquipped = false;
        enabled    = false;
    }
}

// Interface pour les objets qui peuvent prendre des dégâts
public interface IDamageable
{
    void TakeDamage(int damage);
}