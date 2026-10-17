using System;
using Enemies;
using UnityEngine;

public class BackToPoolObjects : MonoBehaviour
{
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent<IEnemy>(out IEnemy enemy))
        {
            enemy.ReturnToPool();
            return;
        }

        if (other.TryGetComponent<MissileBehaviour>(out MissileBehaviour missile))
        {
            missile.ReturnToPool();
            return;
        }
    }
}
