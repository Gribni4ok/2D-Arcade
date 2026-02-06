using UnityEngine;

namespace FoxAndChiks.Creatures
{
    public class CollectedObjectInfo : MonoBehaviour
    {
        public SpriteRenderer SpriteRenderer { get; private set; }
        [SerializeField]
        private Transform topBoundPoint;
        public Transform TopBoundPoint { get => topBoundPoint; }
        public HingeJoint2D Joint2D { get; private set; }
        private void Awake()
        {
            Joint2D = GetComponent<HingeJoint2D>();
            SpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
    }
}
