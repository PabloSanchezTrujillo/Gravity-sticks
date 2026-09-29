using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

public class FollowingEnemyBehaviour : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float maxSpeed;
    [SerializeField] private ParticleSystem explosionVFX;
    [SerializeField] private Transform enemiesSpawnerPool;
    [SerializeField] private EnemiesSpawner enemiesSpawner;
    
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
            _pulseAnimation.Rewind();
            _pulseAnimation.Play();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _spriteRenderer.color = Color.white;
            _pulseAnimation.Stop();
        }
    }
    
    private void Explode()
    {
        explosionVFX.Play();
    }

    public void ReturnToPool()
    {
        gameObject.SetActive(false);
        transform.position = enemiesSpawnerPool.position;
        enemiesSpawner.FollowingEnemiesQueue.Enqueue(gameObject);
    }
}
