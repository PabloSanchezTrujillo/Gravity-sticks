using System;
using UnityEngine;

public class EnemyExplosion : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.TryGetComponent(out Player player))
        {
            Debug.Log($"{other.name} - Enter");
            player.TakeDamage();
        }
    }
}
