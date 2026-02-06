using UnityEngine;

namespace FoxAndChiks.Creatures.Visuals
{
    public class CollectedPrey : MonoBehaviour
    {
        [SerializeField]
        private int maxAngleZ = 20;
        private Quaternion previousRotation;
        private void Start()
        {
            previousRotation = transform.rotation;
        }
        private void Update()
        {
            if (Vector3.Angle(transform.up, Vector3.up) > maxAngleZ)
            {
                transform.rotation = previousRotation;
            }
            else
                previousRotation = transform.rotation;
        }
    }
}
