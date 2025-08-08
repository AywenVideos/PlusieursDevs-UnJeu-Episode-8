using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class BananaSpawn : MonoBehaviour
{
    [Header("Banana Spawner Settings")]
    [SerializeField] private List<GameObject> bananaPool;

    [SerializeField] private int maxActiveBananas = 10;

    private readonly List<GameObject> _activeBananas = new();

    private void Start()
    {
        // Désactiver toutes les bananes au démarrage
        foreach (var banana in bananaPool)
        {
            banana.SetActive(false);
        }

        bananaPool[0].SetActive(true);
        bananaPool[0].transform.SetParent(null);

        bananaPool.RemoveAt(0);
    }

    // Appelée par la banane quand elle est ramassée
    public void OnBananaPickedUp(GameObject banana)
    {
        ActivateBanana(banana);
    }

    private void ActivateBanana(GameObject bananad)
    {
        if (_activeBananas.Count >= maxActiveBananas) return;

        // Trouver une banane inactive
        foreach (var banana in bananaPool.Where(banana => !banana.activeSelf))
        {
            banana.SetActive(true);
            _activeBananas.Add(banana);
            banana.transform.SetParent(null);
            break;
        }
    }

    // Pour retirer une banane de la liste quand elle est consommée/détruite
    public void RemoveBanana(GameObject banana)
    {
        if (!_activeBananas.Contains(banana)) return;
        _activeBananas.Remove(banana);
        banana.SetActive(false);
    }
}