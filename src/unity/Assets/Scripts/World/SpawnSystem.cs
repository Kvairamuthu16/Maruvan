using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Maruvan.AI;

namespace Maruvan.World
{
    [Serializable]
    public struct SpawnGroup
    {
        public string GroupId;
        public GameObject[] EnemyPrefabs;
        public Transform[] SpawnPoints;
        public bool RespawnEnabled;
        public float RespawnDelay;
        public int MaxConcurrent;
    }

    public sealed class SpawnSystem : MonoBehaviour
    {
        [Header("Spawn Groups")]
        [SerializeField] private List<SpawnGroup> spawnGroups;

        [Header("Reinforcement")]
        [SerializeField] private GameObject[] reinforcementPrefabs;
        [SerializeField] private float reinforcementRadius = 60f;
        [SerializeField] private int maxReinforcements = 4;

        [Header("Performance")]
        [SerializeField] private int maxTotalEnemies = 32;

        private readonly Dictionary<string, List<EnemyAIController>> _activeEnemies = new();
        private readonly Dictionary<string, Coroutine> _respawnCoroutines = new();
        private int _totalActiveCount;

        private void Start()
        {
            foreach (var group in spawnGroups)
            {
                _activeEnemies[group.GroupId] = new List<EnemyAIController>();
                SpawnGroup(group);
            }
        }

        private void SpawnGroup(SpawnGroup group)
        {
            foreach (var spawnPoint in group.SpawnPoints)
            {
                if (_totalActiveCount >= maxTotalEnemies) break;

                var prefab = group.EnemyPrefabs[UnityEngine.Random.Range(0, group.EnemyPrefabs.Length)];
                var enemy = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation)
                    .GetComponent<EnemyAIController>();

                if (enemy != null)
                {
                    _activeEnemies[group.GroupId].Add(enemy);
                    _totalActiveCount++;
                    enemy.OnDeath += e => OnEnemyDeath(e, group);
                }
            }
        }

        private void OnEnemyDeath(EnemyAIController enemy, SpawnGroup group)
        {
            _activeEnemies[group.GroupId].Remove(enemy);
            _totalActiveCount--;

            if (group.RespawnEnabled && !_respawnCoroutines.ContainsKey(group.GroupId))
            {
                var co = StartCoroutine(RespawnAfterDelay(group));
                _respawnCoroutines[group.GroupId] = co;
            }
        }

        private IEnumerator RespawnAfterDelay(SpawnGroup group)
        {
            yield return new WaitForSeconds(group.RespawnDelay);
            _respawnCoroutines.Remove(group.GroupId);

            int current = _activeEnemies[group.GroupId].Count;
            if (current < group.MaxConcurrent)
                SpawnGroup(group);
        }

        public void RequestReinforcements(Vector3 location)
        {
            if (_totalActiveCount >= maxTotalEnemies) return;

            int toSpawn = Mathf.Min(maxReinforcements, maxTotalEnemies - _totalActiveCount);
            StartCoroutine(SpawnReinforcements(location, toSpawn));
        }

        private IEnumerator SpawnReinforcements(Vector3 location, int count)
        {
            yield return new WaitForSeconds(15f); // Arrival delay

            for (int i = 0; i < count; i++)
            {
                Vector3 spawnPos = GetValidSpawnPosition(location, reinforcementRadius);
                var prefab = reinforcementPrefabs[UnityEngine.Random.Range(0, reinforcementPrefabs.Length)];
                var enemy = Instantiate(prefab, spawnPos, Quaternion.identity)
                    .GetComponent<EnemyAIController>();

                if (enemy != null)
                {
                    _totalActiveCount++;
                    enemy.ReceiveAlert(location);
                    enemy.OnDeath += e => _totalActiveCount--;
                }

                yield return new WaitForSeconds(0.5f);
            }
        }

        private Vector3 GetValidSpawnPosition(Vector3 center, float radius)
        {
            for (int i = 0; i < 10; i++)
            {
                Vector3 candidate = center + UnityEngine.Random.onUnitSphere * radius;
                candidate.y = center.y;

                if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, 2f, NavMesh.AllAreas))
                {
                    // Ensure not in player's view
                    if (!IsVisibleToCamera(hit.position))
                        return hit.position;
                }
            }
            return center + Vector3.forward * radius;
        }

        private bool IsVisibleToCamera(Vector3 pos)
        {
            var cam = Camera.main;
            if (cam == null) return false;
            var vp = cam.WorldToViewportPoint(pos);
            return vp.x >= 0 && vp.x <= 1 && vp.y >= 0 && vp.y <= 1 && vp.z > 0;
        }

        public int GetActiveEnemyCount() => _totalActiveCount;
        public int GetGroupCount(string groupId) =>
            _activeEnemies.TryGetValue(groupId, out var list) ? list.Count : 0;
    }
}
