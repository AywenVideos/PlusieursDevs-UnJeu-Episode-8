using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameBoyRadar : MonoBehaviour
{
    [Header("Radar Settings")]
    [SerializeField] private GameboySelection GameboySelection;

    [SerializeField] private GameObject RadarPingPrefab;
    [SerializeField] private Transform  RadarSwipeTransform;
    [SerializeField] private Transform  PlayerTransform;
    [SerializeField] private Transform  MainCameraTransform;
    [SerializeField] private float      swipeRotationSpeed = 30f;
    [SerializeField] private float      radarDistance      = 30f;
    [SerializeField] private LayerMask  layerMask;

    private readonly List<Collider> _monsterColliders = new();

    private void CreateRadarPing(Vector2 monsterOnRadar)
    {
        var ping = Instantiate(RadarPingPrefab, Vector3.zero, Quaternion.identity);
        ping.transform.SetParent(transform);
        ping.transform.localPosition = new Vector3(monsterOnRadar.x, monsterOnRadar.y, 0);
        var radarPing = ping.GetComponent<GameBoyRadarPing>();
        radarPing.SetColor(Color.red);
        radarPing.SetPingDuration(1f);
    }

    private void Update()
    {
        if (GameboySelection.gameboyMode != GameboyMode.Radar) return;

        // Rotation du swipe (négative pour le visuel)
        RadarSwipeTransform.Rotate(Vector3.forward, swipeRotationSpeed * -1 * Time.deltaTime);

        // Calcul de la direction du raycast (rotation positive pour le raycast)
        var angleRad      = -RadarSwipeTransform.eulerAngles.z;
        var swipeRotation = Quaternion.AngleAxis(angleRad, Vector3.up);
        var baseDir       = MainCameraTransform.forward;
        baseDir.y = 0;
        baseDir.Normalize();
        var direction = swipeRotation * baseDir;

        if (!Physics.Raycast(PlayerTransform.position, direction, out var hit, radarDistance, layerMask)) return;
        
        if (_monsterColliders.Contains(hit.collider)) return;
        _monsterColliders.Add(hit.collider);

        var dirToMonster = hit.collider.transform.position - PlayerTransform.position;
        var localDir     = MainCameraTransform.InverseTransformDirection(dirToMonster);

        var normalizedDistance = Mathf.Min(localDir.magnitude / radarDistance, 1f);
        var monsterOnRadar = new Vector2(
            localDir.x / radarDistance * 14f,
            localDir.z / radarDistance * 14f
        );

        CreateRadarPing(monsterOnRadar);
        StartCoroutine(ResetRadarPing(hit.collider));
    }

    private IEnumerator ResetRadarPing(Collider monsterColliderHit)
    {
        yield return new WaitForSeconds(1f);
        _monsterColliders.Remove(monsterColliderHit);
    }
}