using System.Collections;
using UnityEngine;

namespace Enemies
{
    public interface IEnemy
    {
        public int Score { get; }
        
        public void ReturnToPool();
        public void InstantiateExplosion();
    }
}
