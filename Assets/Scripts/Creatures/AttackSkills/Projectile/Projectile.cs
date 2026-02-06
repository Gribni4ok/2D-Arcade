using UnityEngine;

    public abstract class Projectile : MonoBehaviour
    {
        [SerializeField]
        [Min(0f)]
        protected float destroyTime;
        protected float destroyTimer;
        public abstract void AddForce(float launchForce);
    }
