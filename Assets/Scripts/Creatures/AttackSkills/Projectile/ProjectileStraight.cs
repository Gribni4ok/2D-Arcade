using UnityEngine;

    public class ProjectileStraight : Projectile
    {
        public override void AddForce(float launchForce)
        {
            GetComponent<Rigidbody2D>().AddForce(transform.right * launchForce, ForceMode2D.Impulse);
        }
        void Start()
        {
            destroyTimer = destroyTime;
        }
        void Update()
        {
            destroyTimer -= Time.deltaTime;
            if (destroyTimer <= 0)
                Destroy(gameObject);
        }
    }
