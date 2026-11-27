using System;
using System.Collections.Generic;
using UnityEngine;

public class MapNpcSpawner : MonoBehaviour
{
    [Serializable]
    public struct NpcSpawnEntry
    {
        public npcDialogue dialogue;
        [Min(0.01f)] public float weight;
    }

    [Header("NPC Source")]
    [Tooltip("If checked, loads all npcDialogue assets from Assets/Resources/<resourcesFolder>.")]
    [SerializeField] private bool loadFromResources = false;
    [SerializeField] private string resourcesFolder = "Dialogues";
    [SerializeField] private List<NpcSpawnEntry> npcPool = new List<NpcSpawnEntry>();
    [SerializeField] private bool allowDuplicateNpcs = true;

    [Header("Spawn Settings")]
    [SerializeField] private int spawnCount = 2;
    [SerializeField] private float zPosition = 0f;

    [Header("Map Bounds (World Space)")]
    [SerializeField] private Vector2 minBounds = new Vector2(-10f, -10f);
    [SerializeField] private Vector2 maxBounds = new Vector2(10f, 10f);
    [SerializeField] private float minSpacing = 1.5f;
    [SerializeField] private int maxAttemptsPerSpawn = 30;

    [Header("Optional Obstacle Avoidance")]
    [SerializeField] private LayerMask obstacleLayers;
    [SerializeField] private float obstacleCheckRadius = 0.5f;

    private readonly List<NpcSpawnEntry> activePool = new List<NpcSpawnEntry>();
    private readonly List<Vector2> spawnedPositions = new List<Vector2>();
    private readonly List<int> usedIndices = new List<int>();

    void Start()
    {
        BuildPool();
        SpawnNpcs();
    }

    public void BuildPool()
    {
        activePool.Clear();

        if (loadFromResources)
        {
            npcDialogue[] loaded = Resources.LoadAll<npcDialogue>(resourcesFolder);
            foreach (npcDialogue d in loaded)
            {
                if (d == null || d.mapPrefab == null) continue;
                activePool.Add(new NpcSpawnEntry
                {
                    dialogue = d,
                    weight = 1f
                });
            }
        }
        else if (npcPool != null)
        {
            foreach (NpcSpawnEntry entry in npcPool)
            {
                if (entry.dialogue == null || entry.dialogue.mapPrefab == null) continue;
                activePool.Add(entry);
            }
        }
    }

    public void SpawnNpcs()
    {
        Debug.Log($"Active pool size: {activePool.Count}");
        if (activePool.Count == 0)
        {
            Debug.LogWarning("MapNpcSpawner: No valid npcDialogue assets with a mapPrefab assigned.");
            return;
        }


        spawnedPositions.Clear();
        usedIndices.Clear();

        for (int i = 0; i < spawnCount; i++)
        {
            if (!TryPickNpcIndex(out int chosenIndex))
            {
                Debug.LogWarning($"No valid position found for spawn {i} (obstacles/spacing/bounds?)");
                break;
            }
            if (!TryFindSpawnPosition(out Vector2 pos))
            {
                Debug.LogWarning($"No valid position found for spawn {i} (obstacles/spacing/bounds?)");
                continue;
            }

            CreateNpcObject(activePool[chosenIndex].dialogue, pos, i);
            spawnedPositions.Add(pos);
            usedIndices.Add(chosenIndex);
        }
    }

    private bool TryPickNpcIndex(out int chosenIndex)
    {
        List<int> candidates = new List<int>();
        float totalWeight = 0f;

        for (int i = 0; i < activePool.Count; i++)
        {
            if (!allowDuplicateNpcs && usedIndices.Contains(i)) continue;

            float w = activePool[i].weight > 0f ? activePool[i].weight : 1f;
            candidates.Add(i);
            totalWeight += w;
        }

        if (candidates.Count == 0 || totalWeight <= 0f)
        {
            chosenIndex = -1;
            return false;
        }

        float roll = UnityEngine.Random.Range(0f, totalWeight);
        float cumulative = 0f;

        foreach (int idx in candidates)
        {
            cumulative += activePool[idx].weight > 0f ? activePool[idx].weight : 1f;
            if (roll <= cumulative)
            {
                chosenIndex = idx;
                return true;
            }
        }

        chosenIndex = candidates[candidates.Count - 1];
        return true;
    }

    private bool TryFindSpawnPosition(out Vector2 validPos)
    {
        for (int attempt = 0; attempt < maxAttemptsPerSpawn; attempt++)
        {
            Vector2 candidate = new Vector2(
                UnityEngine.Random.Range(minBounds.x, maxBounds.x),
                UnityEngine.Random.Range(minBounds.y, maxBounds.y)
            );

            if (obstacleLayers.value != 0 &&
                Physics2D.OverlapCircle(candidate, obstacleCheckRadius, obstacleLayers) != null)
            {
                continue;
            }

            bool tooClose = false;
            foreach (Vector2 existing in spawnedPositions)
            {
                if (Vector2.Distance(candidate, existing) < minSpacing)
                {
                    tooClose = true;
                    break;
                }
            }

            if (!tooClose)
            {
                validPos = candidate;
                return true;
            }
        }

        validPos = Vector2.zero;
        return false;
    }

    private void CreateNpcObject(npcDialogue dialogue, Vector2 pos, int index)
    {
        GameObject obj = Instantiate(
            dialogue.mapPrefab,
            new Vector3(pos.x, pos.y, zPosition),
            Quaternion.identity,
            transform
        );
        obj.name = $"{dialogue.name}_{index + 1}";

        bubbleSpawner bubble = obj.GetComponent<bubbleSpawner>();
        if (bubble != null)
        {
            bubble.dialogue = dialogue;
        }
        else
        {
            Debug.LogWarning($"MapNpcSpawner: {dialogue.mapPrefab.name} is missing a bubbleSpawner component.", obj);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Vector3 center = new Vector3(
            (minBounds.x + maxBounds.x) * 0.5f,
            (minBounds.y + maxBounds.y) * 0.5f,
            zPosition
        );
        Vector3 size = new Vector3(
            Mathf.Abs(maxBounds.x - minBounds.x),
            Mathf.Abs(maxBounds.y - minBounds.y),
            0.1f
        );
        Gizmos.DrawWireCube(center, size);
    }
}