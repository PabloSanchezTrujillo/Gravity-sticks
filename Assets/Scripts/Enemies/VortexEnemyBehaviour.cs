using System.Collections;
using System.Collections.Generic;
using Enemies;
using Unity.Collections.Tests.CoreCLR.TestJobs;
using UnityEngine;

public class VortexEnemyBehaviour : MonoBehaviour, IEnemy
{
    [SerializeField] private float vortexFireRate;
    [SerializeField] private int scoreValue;
    [SerializeField] private VortexSet blueVortexPool;
    [SerializeField] private VortexSet redVortexPool;
    [SerializeField] private Transform playerPosition;
    [SerializeField] private float advanceDistance;
    [SerializeField] private float duration;
    [SerializeField] private Transform enemiesSpawnerPool;
    [SerializeField] private EnemiesSpawner enemiesSpawner;
    [SerializeField] private SpawnArea spawnArea;
    [SerializeField] private ParticleSystem explosion;
    
    public int Score { get => scoreValue; }
    
    private Queue<GameObject> _blueVortexQueue;
    private Queue<GameObject> _redVortexQueue;
    private float _nextTimeToShoot;
    private bool _enableAutoShoot = false;
    
    void Start()
    {
        _blueVortexQueue = blueVortexPool.VortexQueue;
        _redVortexQueue = redVortexPool.VortexQueue;
    }

    private void OnEnable()
    {
        StartCoroutine(MoveToDestination(transform.position));
    }

    private IEnumerator MoveToDestination(Vector3 startPosition)
    {
        Vector2 direction = (playerPosition.position - transform.position).normalized;
        Vector3 targetDestination = startPosition + (Vector3)(direction * advanceDistance);
        float elapsedTime = 0;
        
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            
            float t = elapsedTime / duration;
            transform.position = Vector3.Lerp(startPosition, targetDestination, t);
            
            yield return null; 
        }

        _enableAutoShoot = true;
    }

    void Update()
    {
        if(_enableAutoShoot)
            AutoShoot();
    }
    
    private void AutoShoot()
    {
        if (Time.time >= _nextTimeToShoot)
        {
            _nextTimeToShoot = Time.time + vortexFireRate;
            CreateVortex();
        }
    }

    private void CreateVortex()
    {
        if (_blueVortexQueue.Count > 0 && _redVortexQueue.Count > 0)
        {
            int random = Random.Range(0, 2);
            
            GameObject vortexToSpawn = (random == 0) ? _blueVortexQueue.Dequeue() : _redVortexQueue.Dequeue();

            Vector3 spawnPosition = spawnArea.GetRandomSpawnPosition();
            vortexToSpawn.transform.position = spawnPosition;
            vortexToSpawn.SetActive(true);
        }
    }

    public void ReturnToPool()
    {
        InstantiateExplosion();
        gameObject.SetActive(false);
        transform.position = enemiesSpawnerPool.position;
        enemiesSpawner.MissilesEnemiesQueue.Enqueue(gameObject);
    }

    public void InstantiateExplosion()
    {
        Instantiate(explosion, transform.position, transform.rotation);
    }
}
