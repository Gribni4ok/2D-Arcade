using FoxAndChiks.Creatures.Stats;
using FoxAndChiks.Triggers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FoxAndChiks.Creatures
{
    public class CollectedObjectsController : MonoBehaviour, ICollector
    {
        private IModifiable collector;
        [SerializeField] private CollectedObjectInfo collectedObjectPrefab;
        [SerializeField] private float startRbMass = 0.0012f; // Масса первого объекта на спине
        [SerializeField] private float ignoreObjectsTime = 2f;
        [SerializeField] private float maxSpeedSlow = 0.4f;
        [SerializeField] private int maxObjects = 5;
        [SerializeField] private CollectObjectTrigger catchTrigger;
        [SerializeField] private Transform startBoundPoint;
        private int objectsCount = 0;
        private float ignoreObjectsTimer = 0;

        private List<ICollectable> collectedObjects = new();
        private List<CollectedObjectInfo> collectedObjectsInfo = new();
        private Modifier slowModifier = new(0, true);

        private void Awake()
        {
            collector = GetComponent<IModifiable>();
            if (catchTrigger == null)
            {
                catchTrigger = GetComponentInChildren<CollectObjectTrigger>();
                if (catchTrigger != null)
                    catchTrigger.OnCollectableEnter += CollectPrey;
            }
            else
                catchTrigger.OnCollectableEnter += CollectPrey;

        }
        private void Update()
        {
            if (ignoreObjectsTimer > 0)
                ignoreObjectsTimer -= Time.deltaTime;
        }
        private void CollectPrey(ICollectable prey)
        {
            if (ignoreObjectsTimer > 0)
                return;
            if (objectsCount >= maxObjects)
                return;
            collectedObjects.Add(prey);
            prey.OnCollect();
            CollectObject(prey);

        }
        private void OnDestroy()
        {
            if (catchTrigger != null)
                catchTrigger.OnCollectableEnter -= CollectPrey;
        }
        private void ResetIgnorePreyTimer()
        {
            ignoreObjectsTimer = ignoreObjectsTime;
        }
        public void Lose(int loseAmount = 1)
        {
            ResetIgnorePreyTimer();
            StartCoroutine(ReleaseLast(loseAmount));
        }
        // С небольшой задержкой уничтожается loseAmount последних GameObject из collectedObjectsInfo,
        // такое же количество последних GameObject телепортируется к игроку и удаляется из collectedObjects,
        // обновляется счёт добычи на спине на -loseAmount
        IEnumerator ReleaseLast(int loseAmount)
        {
            if (objectsCount <= 0)
                yield break;
            yield return new WaitForSeconds(0.05f);
            for (int i = objectsCount - 1; i >= objectsCount - loseAmount; i--)
            {
                if (i < 0) break;
                collectedObjects[i].OnLose();
                collectedObjects[i].transform.position = transform.position;
                collectedObjects.RemoveAt(i);
                Destroy(collectedObjectsInfo[i].gameObject);
                collectedObjectsInfo.RemoveAt(i);
            }
            objectsCount -= loseAmount;
            if (objectsCount < 0)
                objectsCount = 0;
            UpdateSpeed();
        }

        // Уничтожаются все GameObject из preysOnBack и preysDeactivated,
        // preyOnBack конвертируется в очки и обнуляется
        public void Deliver()
        {
            UIManager.Instance.CollectedPrey?.Invoke(objectsCount);
            if (objectsCount <= 0)
                return;
            for (int i = objectsCount - 1; i >= 0; i--)
            {
                Destroy(collectedObjectsInfo[i].gameObject);
                collectedObjectsInfo.RemoveAt(i);
                collectedObjects[i].OnDeliver();
                collectedObjects.RemoveAt(i);
            }
            objectsCount = 0;
            UpdateSpeed();
        }
        // Создаёт GameObject из caughtPreyPrefab и добавляет в preysOnBack,
        // создаёт связь между созданным объектом и предыдущим через DistanceJoint2D для создания эффекта падающей башни
        private void CollectObject(ICollectable collectable)
        {
            //+++Спавнить относительно последней курицы, а не лисы + изменять ротацию курицы, как у той, к которой она привязывается
            GameObject collectedObject = null;
            if (objectsCount == 0)
                collectedObject = Instantiate(collectedObjectPrefab.gameObject, startBoundPoint.position, collectedObjectPrefab.transform.rotation);
            else
                collectedObject = Instantiate(collectedObjectPrefab.gameObject, collectedObjectsInfo[objectsCount - 1].TopBoundPoint.position, collectedObjectsInfo[collectedObjectsInfo.Count - 1].transform.rotation);
            collectedObjectsInfo.Add(collectedObject.GetComponent<CollectedObjectInfo>());
            collectedObject.GetComponent<CollectedObjectInfo>().SpriteRenderer.sprite = collectable.GetCollectedStateSprite();
            HingeJoint2D joint = collectedObject.GetComponent<HingeJoint2D>();
            if (objectsCount == 0)
            {
                joint.connectedBody = GetComponent<Rigidbody2D>();
                joint.connectedAnchor = startBoundPoint.localPosition;
            }
            else
            {
                joint.connectedBody = collectedObjectsInfo[objectsCount - 1].GetComponent<Rigidbody2D>();
                joint.connectedAnchor = collectedObjectsInfo[objectsCount - 1].TopBoundPoint.localPosition;
            }
            objectsCount++;
            UpdateSpeed();
            collectedObject.GetComponent<Rigidbody2D>().mass = startRbMass - (objectsCount - 1) * 0.0001f;
        }
        // Накладывает модификатор скорости на игрока, значения которого рассчитываются на основе количества добычи на спине
        private void UpdateSpeed()
        {
            collector.RemoveStatModifier(CreatureStatType.Speed, slowModifier);
            slowModifier.Value = -objectsCount * (maxSpeedSlow / (float)maxObjects);
            collector.AddStatModifier(CreatureStatType.Speed, slowModifier);
        }

        public List<ICollectable> GetCollectedObjects()
        {
            throw new System.NotImplementedException();
        }
    }
}