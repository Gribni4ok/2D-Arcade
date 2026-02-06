using UnityEngine;

namespace FoxAndChiks.UI.Menu
{
    public class MainMenuFallingObject : MonoBehaviour
    {
        public SpriteRenderer SpriteRenderer { get; private set; }

        private float maxFallSpeed = 6f;
        private float maxRotationSpeed = 45f;
        private float maxScale = 2.5f;
        private float destroyTimer = 7.5f;

        private float fallSpeed;
        private float rotationSpeed;

        private void Awake()
        {
            SpriteRenderer = GetComponent<SpriteRenderer>();
        }
        private void Start()
        {
            fallSpeed = Random.Range(maxFallSpeed / 3f, maxFallSpeed);
            rotationSpeed = Random.Range(-maxRotationSpeed, maxRotationSpeed);
            transform.localScale = transform.localScale * Random.Range(1f, maxScale);
        }
        // Объект падает и вращается вокруг своей оси
        private void Update()
        {
            transform.Translate(Vector2.down * fallSpeed * Time.deltaTime, Space.World);
            transform.Rotate(new Vector3(0, 0, rotationSpeed) * Time.deltaTime);
            destroyTimer -= Time.deltaTime;
            if (destroyTimer <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
