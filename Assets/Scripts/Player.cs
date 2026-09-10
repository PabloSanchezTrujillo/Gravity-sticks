using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private float fireRate = 5f;
    [SerializeField] private Transform firePoint;
    [SerializeField] private Transform vortexPoint;
    [SerializeField] private MissilesSet missilesSet;
    [SerializeField] private VortexSet blueVortexSet;
    [SerializeField] private VortexSet redVortexSet;
    [SerializeField] private InputActionReference spawnRepulsionVortexAction;
    [SerializeField] private InputActionReference spawnAttractionVortexAction;
    
    private float _nextTimeToShoot = 0f;
    private Queue<GameObject> _missilesQueue;
    private Queue<GameObject> _blueVortexQueue;
    private Queue<GameObject> _redVortexQueue;
    
    private void Start()
    {
        _missilesQueue = missilesSet.MissilesQueue;
        _blueVortexQueue = blueVortexSet.VortexQueue;
        _redVortexQueue = redVortexSet.VortexQueue;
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

    private void OnEnable()
    {
        spawnRepulsionVortexAction.action.started += SpawnBlueVortex;
        spawnAttractionVortexAction.action.started += SpawnRedVortex;
    }

    private void OnDisable()
    {
        spawnRepulsionVortexAction.action.started -= SpawnBlueVortex;
        spawnAttractionVortexAction.action.started -= SpawnRedVortex;
    }

    private void SpawnBlueVortex(InputAction.CallbackContext context)
    {
        if (_blueVortexQueue.Count > 0)
        {
            GameObject blueVortex = _blueVortexQueue.Dequeue();
            blueVortex.transform.position = vortexPoint.position;
            blueVortex.transform.rotation = vortexPoint.rotation;
            blueVortex.SetActive(true);
        }
    }

    private void SpawnRedVortex(InputAction.CallbackContext context)
    {
        if (_redVortexQueue.Count > 0)
        {
            GameObject redVortex = _redVortexQueue.Dequeue();
            redVortex.transform.position = vortexPoint.position;
            redVortex.transform.rotation = vortexPoint.rotation;
            redVortex.SetActive(true);
        }
    }
}
