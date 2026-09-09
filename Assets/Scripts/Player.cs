using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private float fireRate = 5f;
    [SerializeField] private Transform firePoint;
    [SerializeField] private MissilesSet missilesSet;

    private float _nextTimeToShoot = 0f;
    private Queue<GameObject> _missilesQueue;
    private PlayerInput _input;

    private void Start()
    {
        _missilesQueue = missilesSet.MissilesQueue;
        _input = GetComponent<PlayerInput>();
        
        // _input.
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
            _nextTimeToShoot = Time.time + (1f / fireRate);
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
