using System.Collections.Generic;
using UnityEngine;

public class MissilesSet : MonoBehaviour
{
    [SerializeField] private List<GameObject> missilesList = new List<GameObject>();

    public Queue<GameObject> MissilesQueue => _missilesQueue;
    
    private Queue<GameObject> _missilesQueue = new Queue<GameObject>();

    private void Awake()
    {
        foreach (GameObject missile in missilesList)
        {
            _missilesQueue.Enqueue(missile);
        }
    }
}
