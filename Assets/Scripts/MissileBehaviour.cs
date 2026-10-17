using System;
using System.Collections;
using Enemies;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

public class MissileBehaviour : MonoBehaviour
{
    [SerializeField] private Transform missilesPool;
    [SerializeField] private MissilesSet missilesSet;
    [SerializeField] private float speed;
    [SerializeField] private ParticleSystem particleExplosion;
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private bool isEnemyMissile;
    
    private Rigidbody2D _rigidbody;
    private bool _isMoving;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        _isMoving = true;
    }

    private void FixedUpdate()
    {
        if (_isMoving)
        {
            _rigidbody.linearVelocity = (Vector2)transform.up * speed;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out IEnemy enemy))
        {
            StartCoroutine(SpawnExplosion(enemy));
        }

        if (other.TryGetComponent(out Player player))
        {
            StartCoroutine(SpawnExplosion(player));
        }
    }

    public void ReturnToPool()
    {
        _isMoving = false;
        transform.position = missilesPool.position;
        gameObject.SetActive(false);

        if (isEnemyMissile)
        {
            missilesSet.EnemyMissilesQueue.Enqueue(gameObject);
        }
        else
        {
            missilesSet.MissilesQueue.Enqueue(gameObject);
        }
    }

    private void StopMissile()
    {
        _isMoving = false;
        _rigidbody.linearVelocity = Vector2.zero;
        _rigidbody.angularVelocity = 0f;
        _rigidbody.linearDamping = 0f;
        _rigidbody.angularDamping = 0f;
    }

    private IEnumerator SpawnExplosion(IEnemy enemy)
    {
        // Missile behaviour
        StopMissile();
        particleExplosion.Play();
        enemy.ReturnToPool();
        
        // Score behaviour
        scoreManager.AddToCombo(enemy.Score);
        
        yield return new WaitForSeconds(particleExplosion.main.duration);
        ReturnToPool();
    }

    private IEnumerator SpawnExplosion(Player player)
    {
        StopMissile();
        particleExplosion.Play();
        player.TakeDamage();
        
        yield return new WaitForSeconds(particleExplosion.main.duration);
        ReturnToPool();
    }
}
