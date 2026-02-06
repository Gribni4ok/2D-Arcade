using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace FoxAndChiks.UI.Menu
{
    public class MainMenuBackground : MonoBehaviour
    {
        [SerializeField]
        private GameObject fallObjPrefab;
        [SerializeField]
        private Sprite[] sprites;
        [SerializeField]
        private float maxSpawnTime = 2f;
        [SerializeField]
        private float minSpawnTime = 0.5f;
        private float timer = 0;
        private float xRange = 10f;
        private float yPos = 7.5f;
        private void Update()
        {
            if (timer <= 0)
            {
                SpawnFallingObject(new Vector2(Random.Range(-xRange, xRange), yPos));
                timer = Random.Range(minSpawnTime, maxSpawnTime);
            }
            timer -= Time.deltaTime;
        }
        private void SpawnFallingObject(Vector2 position)
        {
            GameObject obj = Instantiate(fallObjPrefab, position, fallObjPrefab.transform.rotation);
            MainMenuFallingObject fallObj;
            if (obj.TryGetComponent<MainMenuFallingObject>(out fallObj) && sprites.Length > 0)
            {
                fallObj.SpriteRenderer.sprite = sprites[Random.Range(0, sprites.Length)];
            }

        }
    }
}