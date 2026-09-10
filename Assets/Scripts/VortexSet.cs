using System;
using System.Collections.Generic;
using UnityEngine;

public class VortexSet : MonoBehaviour
{
    [SerializeField] private List<GameObject> vortexList = new List<GameObject>();

    public Queue<GameObject> VortexQueue => _vortexQueue;
    
    private Queue<GameObject> _vortexQueue = new Queue<GameObject>();

    private void Awake()
    {
        foreach (GameObject vortex in vortexList)
        {
            _vortexQueue.Enqueue(vortex);
        }
    }
}
