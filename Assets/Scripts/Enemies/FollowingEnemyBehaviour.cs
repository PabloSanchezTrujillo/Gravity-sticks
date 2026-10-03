using System;
using System.Collections;
using Enemies;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

public class FollowingEnemyBehaviour : MonoBehaviour, IEnemy
{
    [SerializeField] private float speed;
    [SerializeField] private float maxSpeed;
    [SerializeField] private int scoreValue;
    [SerializeField] private ParticleSystem explosionVFX;
    [SerializeField] private Transform enemiesSpawnerPool;
    [SerializeField] private EnemiesSpawner enemiesSpawner;
    [SerializeField] private GameObject explosionRadius;
    [SerializeField] private ParticleSystem explosion;
    
    public int Score { get => scoreValue; }
    
    private Rigidbody2D _rigidbody2D;
    private Transform _playerTransform;
    private Animation _pulseAnimation;
    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _playerTransform = GameObject.FindWithTag("Player").transform;
        _pulseAnimation = GetComponent<Animation>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 direction = _playerTransform.position - transform.position;
        _rigidbody2D.linearVelocity = Vector2.ClampMagnitude(direction, maxSpeed) *  speed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _pulseAnimation.Play();
        }
    }
    
    private void Explode()
    {
        explosionRadius.SetActive(true);
        explosionVFX.Play();
    }

    public void ReturnToPool()
    {
        InstantiateExplosion();
        gameObject.SetActive(false);
        transform.position = enemiesSpawnerPool.position;
        enemiesSpawner.FollowingEnemiesQueue.Enqueue(gameObject);
    }

    public void InstantiateExplosion()
    {
        Instantiate(explosion, transform.position, transform.rotation);
    }
}
