using System;
using System.Collections;
using System.Transactions;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(CircleCollider2D))]
public class VortexBehaviour : MonoBehaviour
{
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private float maxForce = 20f;
    [SerializeField] private float minForce = 1f;
    [SerializeField] private float maxDrag = 5f;
    [SerializeField] private int maxTurnAngle = 45;
    [SerializeField] private float rotationSpeed = 3f;
    [SerializeField] private ForceMode2D forceMode = ForceMode2D.Force;
    [SerializeField] private GravityMode gravityMode = GravityMode.Attract;
    [SerializeField] private VortexSet vortexSet;

    public enum GravityMode
    {
        Attract,
        Repel
    }
    
    private CircleCollider2D _vortexCollider;
    private float _vortexRadius;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _vortexCollider = GetComponent<CircleCollider2D>();
        _vortexRadius = _vortexCollider.radius * Mathf.Max(transform.localScale.x, transform.localScale.y);
    }

    private void OnEnable()
    {
        StartCoroutine(Autodestroy());
    }

    private void ReturnToPool()
    {
        gameObject.SetActive(false);
        gameObject.transform.position = vortexSet.transform.position;
        vortexSet.VortexQueue.Enqueue(gameObject);
    }

    private IEnumerator Autodestroy()
    {
        yield return new WaitForSeconds(lifeTime);
        
        ReturnToPool();
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.attachedRigidbody == null)
            return;
        
        Vector2 vortexCenter = transform.position;
        Vector2 objectPosition = other.transform.position;
        Vector2 baseDirection = vortexCenter - objectPosition;
        Vector2 effectiveDirection = (gravityMode == GravityMode.Attract) ? baseDirection : -baseDirection;
        float distance = baseDirection.magnitude;
        
        // Evitar división por cero si el objeto está exactamente en el centro
        if (distance < 0.01f) return;
        
        float proximityRatio = 1f - Mathf.Clamp01(distance / _vortexRadius);
        float forceMagnitude = Mathf.Lerp(minForce, maxForce, proximityRatio);
        
        other.attachedRigidbody.AddForce(effectiveDirection.normalized * forceMagnitude, forceMode);
        other.attachedRigidbody.linearDamping = Mathf.Lerp(1f, maxDrag, proximityRatio);
        
        ApplyGradualTurn(other.transform, effectiveDirection, proximityRatio);
    }

    private void ApplyGradualTurn(Transform objectTransform, Vector2 directionToCenter, float proximityRatio)
    {
        float angleDirectToCenter = Mathf.Atan2(directionToCenter.y, directionToCenter.x) * Mathf.Rad2Deg - 90f;
        Quaternion directRotation = Quaternion.Euler(0f, 0f,  angleDirectToCenter);
        float maxCurrentAngle = maxTurnAngle * proximityRatio;
        
        Quaternion targetRotation = Quaternion.RotateTowards(
            objectTransform.rotation,
            directRotation,
            maxCurrentAngle);

        objectTransform.rotation = Quaternion.Slerp(
            objectTransform.rotation,
            targetRotation,
            Time.fixedDeltaTime * rotationSpeed);
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.attachedRigidbody != null)
        {
            other.attachedRigidbody.linearDamping = 0f;
        }
    }
}
