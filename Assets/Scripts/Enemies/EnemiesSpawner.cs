using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemiesSpawner : MonoBehaviour
{
    [SerializeField] private float spawnTime;
    [SerializeField] private List<Transform> SpawnPoints = new List<Transform>();
    [SerializeField] private List<GameObject> followingEnemies;
    
    public Queue<GameObject> FollowingEnemiesQueue => _followingEnemiesPool;
    
    private Queue<GameObject> _followingEnemiesPool = new Queue<GameObject>();
    private Timer _spawnTimer;

    private void Awake()
    {
        foreach (GameObject followingEnemy in followingEnemies)
        {
            _followingEnemiesPool.Enqueue(followingEnemy);
        }

        _spawnTimer.duration = spawnTime;
        _spawnTimer.repeats = true;
        _spawnTimer.Restart();
    }

    private void Update()
    {
        if (_spawnTimer.HasExpired)
        {
            SpawnFollowingEnemies();
        }
    }

    private void SpawnFollowingEnemies()
    {
        GameObject enemyToSpawn = _followingEnemiesPool.Dequeue();
        enemyToSpawn.transform.position = SelectRandomEnemySpawn().position;
        enemyToSpawn.SetActive(true);
    }

    private Transform SelectRandomEnemySpawn() => SpawnPoints[Random.Range(0, SpawnPoints.Count)];
}
