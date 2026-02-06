using FoxAndChiks.Game;
using UnityEngine;

namespace FoxAndChiks.Creatures.Spawner
{
    public class SpawnRepeater : MonoBehaviour, IGameStateListener
    {
        [SerializeField]
        private Transform parent;
        [SerializeField]
        private GameObject[] objectsToSpawn;
        [SerializeField]
        private float spawnInterval = 30f;
        private float spawnTimer;
        [SerializeField]
        [Tooltip("True - случайный выбор из списка, false - кольцевой перебор")]
        private bool randomSelection = true;
        private int spawnIndex = 0;
        [SerializeField]
        private bool isSpawnersActive = true;
        private void Awake()
        {
            if (parent == null)
                parent = transform;
            spawnTimer = spawnInterval;
            if (objectsToSpawn == null || objectsToSpawn.Length == 0)
                isSpawnersActive = false;
        }
        private void Start()
        {
            GameStateManager.Instance.GameStateChanged += OnGameStateChanged;
        }
        private void OnDestroy()
        {
            GameStateManager.Instance.GameStateChanged -= OnGameStateChanged;
        }
        public void Update()
        {
            if (!isSpawnersActive)
                return;
            if (spawnTimer <= 0)
            {
                Spawn();
                spawnTimer = spawnInterval;
            }
            spawnTimer -= Time.deltaTime;
        }
        private void Spawn()
        {
            if (randomSelection)
            {
                spawnIndex = Random.Range(0, objectsToSpawn.Length);
            }
            else
            {
                spawnIndex++;
                if (spawnIndex == objectsToSpawn.Length)
                    spawnIndex = 0;
            }
            GameObject.Instantiate(objectsToSpawn[spawnIndex], transform.position, objectsToSpawn[spawnIndex].transform.rotation, parent);

        }
        public void OnGameStateChanged(GameState state)
        {
            switch (state)
            {
                case GameState.Start:
                    isSpawnersActive = true;
                    break;
                case GameState.End:
                    isSpawnersActive = false;
                    break;
                default: break;
            }
        }
    }
}
