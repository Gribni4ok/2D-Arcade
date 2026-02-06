using UnityEngine;

namespace FoxAndChiks.Level.MovementZone
{
    public class SinglePointZone : Zone
    {
        [SerializeField]
        private float radius = 5f;
        public override Vector2 GetRandomPoint()
        {
            return (Vector2)transform.position + Random.insideUnitCircle * radius;
        }
    }
}