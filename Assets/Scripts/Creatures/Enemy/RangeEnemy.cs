using UnityEngine;

namespace FoxAndChiks.Creatures
{
    public abstract class RangeEnemy : Enemy
    {
        [SerializeField]
        private GameObject throwablePrefab;
        public GameObject ThrowablePrefab { get => throwablePrefab; }
        [SerializeField]
        private Transform throwPoint;
        public Transform ThrowPoint { get => throwPoint; }
    }
}