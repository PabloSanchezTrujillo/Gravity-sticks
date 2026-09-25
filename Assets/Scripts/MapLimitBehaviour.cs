using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

public class MapLimitBehaviour : MonoBehaviour
{
    [SerializeField] private Transform missilesPool;
    [SerializeField] private MissilesSet missilesSet;
    
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Missile") && 
            other.gameObject.TryGetComponent(out MissileBehaviour missile))
        {
            missile.ReturnToPool();
        }
    }
}
