using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;
using System;
using System.Linq;

public class CreatureSpawner : GameEventManager
{
    [Header("GameEvent")]
    [SerializeField] private GameEvent Listen_DialogueOnFirstMaxDialogue;

    [SerializeField] private GameEvent Listen_CottageOnTraverseDoor;

    [Header("Réferences")]
    [SerializeField] public Transform NightIndicatorTransform;

    [Header("Liste des créatures à instancier")]
    public List<GameObject> creaturePrefabs;

    public  Transform[] spawnPoints;
    private GameObject  _currentCreature;
    public  Transform   player;


    private Action<GameEventParam> ActionDialogueOnFirstMaxDialogue => OnFirstMaxDialogue;

    private void OnFirstMaxDialogue(GameEventParam param)
    {
        SpawnCreature();
    }

    private Action<GameEventParam> ActionCottageOnTraverseDoor => OnTraverseDoor;

    private void OnTraverseDoor(GameEventParam param)
    {
        var isInside = param.BoolValue;
        if (GameManager.Singleton.GameState == EGameState.RienEstArrive) return;

        if (isInside)
        {
            DespawnCreature();
        }
        else
        {
            SpawnCreature();
        }
    }

    protected override void InitEvents()
    {
        Events.Add(Listen_DialogueOnFirstMaxDialogue, ActionDialogueOnFirstMaxDialogue);
        Events.Add(Listen_CottageOnTraverseDoor,      ActionCottageOnTraverseDoor);
    }

    private void SpawnCreature()
    {
        if (creaturePrefabs.Count == 0 || spawnPoints.Length == 0) return;

        // Filtrer les points de spawn à moins de 40 unités du joueur
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player").transform;

        var validSpawns = spawnPoints.Where(sp => Vector3.Distance(sp.position, player.position) <= 100f).ToList();
        if (validSpawns.Count == 0) return;

        // Choisir un prefab et un point de spawn valide aléatoire
        var prefab     = creaturePrefabs[UnityEngine.Random.Range(0, creaturePrefabs.Count)];
        var spawnPoint = validSpawns[UnityEngine.Random.Range(0,     validSpawns.Count)];

        // Trouver une position valide sur le NavMesh
        var spawnPos = spawnPoint.position;
        if (NavMesh.SamplePosition(spawnPos, out var hit, 5f, NavMesh.AllAreas))
        {
            _currentCreature = Instantiate(prefab, hit.position, Quaternion.identity);

            // S'abonner à la mort de la créature
            var controller = _currentCreature.GetComponent<CreatureController>();
            controller.NightIndicatorTransform = NightIndicatorTransform;
            if (controller != null)
            {
                controller.OnDeath += OnCreatureDeath;
            }
        }
        else
        {
            Debug.LogWarning("Aucune position NavMesh valide trouvée pour le spawn.");
        }
    }

    private void DespawnCreature()
    {
        _currentCreature.GetComponent<CreatureController>().Despawn();
        Destroy(_currentCreature);
    }

    private void OnCreatureDeath()
    {
        // Désabonnement pour éviter les fuites mémoire
        if (_currentCreature != null)
        {
            var controller = _currentCreature.GetComponent<CreatureController>();
            if (controller != null)
                controller.OnDeath -= OnCreatureDeath;
        }

        // Instancier une nouvelle créature
        SpawnCreature();
    }
}