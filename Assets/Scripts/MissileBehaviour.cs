using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

public class MissileBehaviour : MonoBehaviour
{
    [SerializeField] private Transform missilesPool;
    [SerializeField] private MissilesSet missilesSet;
    [SerializeField] private float speed;
    [SerializeField] private ParticleSystem particleExplosion;
    
    private Rigidbody2D _rigidbody;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        StartCoroutine(SpawnExplosion());
    }

    private void FixedUpdate()
    {
        _rigidbody.linearVelocity = (Vector2)transform.up * speed;
    }

    public void ReturnToPool()
    {
        transform.position = missilesPool.position;
        gameObject.SetActive(false);
        missilesSet.MissilesQueue.Enqueue(gameObject);
    }

    private void StopMissile()
    {
        _rigidbody.linearVelocity = Vector2.zero;
        _rigidbody.angularVelocity = 0f;
        _rigidbody.linearDamping = 0f;
        _rigidbody.angularDamping = 0f;
    }

    private IEnumerator SpawnExplosion()
    {
        yield return new WaitForSeconds(0.5f);
        StopMissile();
        particleExplosion.Play();
        
        yield return new WaitForSeconds(particleExplosion.main.duration);
        ReturnToPool();
    }
}
