using System.Collections.Generic;
using UnityEngine;

public class MissilesEnemyBehaviour : MonoBehaviour
{
    [SerializeField] private float  missilesFireRate;
    [SerializeField] private MissilesSet missilesSet;
    [SerializeField] private Transform firePoint;

    private Queue<GameObject> _missilesQueue;
    private float _nextTimeToShoot;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _missilesQueue = missilesSet.EnemyMissilesQueue;
    }

    // Update is called once per frame
    void Update()
    {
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
            missile.transform.rotation = firePoint.parent.rotation;
            missile.SetActive(true);
        }
    }
}
