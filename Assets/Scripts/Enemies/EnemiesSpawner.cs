using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemiesSpawner : MonoBehaviour
{
    [SerializeField] private float spawnTime;
    [SerializeField] private List<Transform> SpawnPoints = new List<Transform>();
    [SerializeField] private List<GameObject> followingEnemies;
    [SerializeField] private List<GameObject> missilesEnemies;
    [SerializeField] private List<GameObject> vortexEnemies;
    [SerializeField] [Range(0, 1)] private float minRandomThreshold;
    [SerializeField] [Range(0, 1)] private float maxRandomThreshold;
    
    public Queue<GameObject> FollowingEnemiesQueue => _followingEnemiesPool;
    public Queue<GameObject> MissilesEnemiesQueue => _missileEnemiesPool;
    public Queue<GameObject> VortexEnemiesQueue => _vortexEnemiesPool;

    private Queue<GameObject> _followingEnemiesPool = new();
    private Queue<GameObject> _missileEnemiesPool = new();
    private Queue<GameObject> _vortexEnemiesPool = new();
    private Timer _spawnTimer;

    private void Awake()
    {
        foreach (GameObject followingEnemy in followingEnemies)
        {
            _followingEnemiesPool.Enqueue(followingEnemy);
        }

        foreach (GameObject missilesEnemy in missilesEnemies)
        {
            _missileEnemiesPool.Enqueue(missilesEnemy);
        }

        foreach (GameObject vortexEnemy in vortexEnemies)
        {
            _vortexEnemiesPool.Enqueue(vortexEnemy);
        }

        _spawnTimer.duration = spawnTime;
        _spawnTimer.repeats = true;
        _spawnTimer.Restart();
    }

    private void Update()
    {
        if (_spawnTimer.HasExpired)
        {
            // Spawn following enemy | minThreshold | Spawn missiles enemy | maxThreshold | Spawn vortex enemy
            float randomSpawn = Random.Range(0f, 1f);

            if (randomSpawn < minRandomThreshold)
            {
                SpawnFollowingEnemies();
            }
            else if (randomSpawn > maxRandomThreshold)
            {
                SpawnVortexEnemies();
            }
            else
            {
                SpawnMissileEnemies();
            }
        }
    }

    private void SpawnFollowingEnemies()
    {
        GameObject enemyToSpawn = _followingEnemiesPool.Dequeue();
        enemyToSpawn.transform.position = SelectRandomEnemySpawn().position;
        enemyToSpawn.SetActive(true);
    }

    private void SpawnMissileEnemies()
    {
        GameObject enemyToSpawn = _missileEnemiesPool.Dequeue();
        enemyToSpawn.transform.position = SelectRandomEnemySpawn().position;
        enemyToSpawn.SetActive(true);
    }

    private void SpawnVortexEnemies()
    {
        GameObject enemyToSpawn = _vortexEnemiesPool.Dequeue();
        enemyToSpawn.transform.position = SelectRandomEnemySpawn().position;
        enemyToSpawn.SetActive(true);
    }

    private Transform SelectRandomEnemySpawn() => SpawnPoints[Random.Range(0, SpawnPoints.Count)];
}
