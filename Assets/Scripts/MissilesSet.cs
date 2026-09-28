using System.Collections.Generic;
using UnityEngine;

public class MissilesSet : MonoBehaviour
{
    [SerializeField] private List<GameObject> missilesList = new List<GameObject>();
    [SerializeField] private List<GameObject> enemyMissilesList = new List<GameObject>();
    
    public Queue<GameObject> MissilesQueue => _missilesQueue;
    public Queue<GameObject> EnemyMissilesQueue => _enemyMissilesQueue;

    private Queue<GameObject> _missilesQueue = new Queue<GameObject>();
    private Queue<GameObject> _enemyMissilesQueue =  new Queue<GameObject>();

    private void Awake()
    {
        foreach (GameObject missile in missilesList)
        {
            _missilesQueue.Enqueue(missile);
        }

        foreach (GameObject missile in enemyMissilesList)
        {
            _enemyMissilesQueue.Enqueue(missile);
        }
    }
}
