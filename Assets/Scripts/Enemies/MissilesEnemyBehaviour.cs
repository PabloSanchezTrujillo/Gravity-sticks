using System;
using System.Collections;
using System.Collections.Generic;
using Enemies;
using UnityEngine;

public class MissilesEnemyBehaviour : MonoBehaviour, IEnemy
{
    [SerializeField] private float  missilesFireRate;
    [SerializeField] private int scoreValue;
    [SerializeField] private MissilesSet missilesSet;
    [SerializeField] private Transform firePoint;
    [SerializeField] private Transform playerPosition;
    [SerializeField] private float advanceDistance;
    [SerializeField] private float duration;
    [SerializeField] private Transform enemiesSpawnerPool;
    [SerializeField] private EnemiesSpawner enemiesSpawner;
    [SerializeField] private ParticleSystem explosion;
    
    public int Score { get => scoreValue; }
    
    private Queue<GameObject> _missilesQueue;
    private float _nextTimeToShoot;
    private bool _enableAutoShoot = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _missilesQueue = missilesSet.EnemyMissilesQueue;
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

    // Update is called once per frame
    void Update()
    {
        if(_enableAutoShoot)
            AutoShoot();
    }
    
    private void AutoShoot()
    {
        if (Time.time >= _nextTimeToShoot)
        {
            _nextTimeToShoot = Time.time + missilesFireRate;
            Shoot();
        }
    }

    private void Shoot()
    {
        if (_missilesQueue.Count > 0)
        {
            GameObject missile = _missilesQueue.Dequeue();
            missile.transform.position = firePoint.position;
            
            Vector3 direction = playerPosition.position - missile.transform.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            missile.transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f);
            
            missile.SetActive(true);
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
