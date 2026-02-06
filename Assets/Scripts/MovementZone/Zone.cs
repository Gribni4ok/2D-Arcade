using UnityEngine;

namespace FoxAndChiks.Level.MovementZone
{
    public abstract class Zone : MonoBehaviour
    {
        public abstract Vector2 GetRandomPoint();
    }
}