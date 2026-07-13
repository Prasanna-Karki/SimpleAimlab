using UnityEngine;
using System.Collections.Generic;

public class TargetSpawner : MonoBehaviour
{
    [Header("References")]
    public GameObject targetPrefab;
    public Transform[] spawnPoints;   // Empty GameObjects placed around the range

    [Header("Settings")]
    public float spawnInterval = 1.2f;
    public int maxActiveTargets = 5;

    private List<GameObject> activeTargets = new List<GameObject>();

    private void Start()
    {
        InvokeRepeating(nameof(TrySpawnTarget), 0.5f, spawnInterval);
    }

    private void TrySpawnTarget()
    {
        activeTargets.RemoveAll(t => t == null);

        if (activeTargets.Count >= maxActiveTargets || spawnPoints.Length == 0)
            return;

        Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
        GameObject newTarget = Instantiate(targetPrefab, point.position, Quaternion.identity);
        activeTargets.Add(newTarget);
    }
}
