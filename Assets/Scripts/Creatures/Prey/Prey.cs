using FoxAndChiks.DataManagament;
using UnityEngine;

namespace FoxAndChiks.Creatures
{
    public abstract class Prey : Creature, ICollectable
    {
        [SerializeField]
        private Sprite collectedStateSprite;
        [SerializeField]
        private int scoreValue;
        protected override void Awake()
        {
            base.Awake();
            if (collectedStateSprite == null)
            {
                SpriteRenderer spriteRenderer = GetComponentInChildren<SpriteRenderer>();
                if (spriteRenderer != null)
                    collectedStateSprite = spriteRenderer.sprite;
            }
        }
        public Sprite GetCollectedStateSprite()
        {
            return collectedStateSprite;
        }

        public void OnDeliver()
        {
            GameDataManager.Instance.AddScore(scoreValue);
            Destroy(gameObject);
        }

        public void OnCollect()
        {
            gameObject.SetActive(false);
        }

        public void OnLose()
        {
            gameObject.SetActive(true);
        }
    }
}