using FoxAndChiks.Constants;
using FoxAndChiks.Creatures;
using FoxAndChiks.Creatures.Stats;
using System.Collections;
using UnityEngine;

namespace FoxAndChiks.Triggers
{
    public class DetectPlayerTrigger : MonoBehaviour
    {
        private Creature detecter;
        private float checkIfInRangeTimer = 0.1f;
        private bool isInTrigger = false;
        private void Start()
        {
            detecter = gameObject.GetComponentInParent<Creature>();
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.transform.CompareTag(ConstTags.PLAYER_TAG))
            {
                isInTrigger = true;
                StartCoroutine(TryToDetectPlayer(other));
            }
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.transform.CompareTag(ConstTags.PLAYER_TAG))
            {
                isInTrigger = false;
                detecter.FlagsHandler.IsPlayerVisible = false;
            }
        }
        IEnumerator TryToDetectPlayer(Collider2D target)
        {
            float dist;
            float radius = GetComponent<CircleCollider2D>().radius;
            if (target.GetComponent<Creature>().GetStat(CreatureStatType.Visibility, out var visibilityValue))
                radius *= visibilityValue;
            else
                CustomDebugger.LogError("Отсутствует характеристика " + CreatureStatType.Visibility);

            while (isInTrigger)
            {
                dist = Vector2.Distance(transform.position, target.ClosestPoint(transform.position));
                if (dist <= radius)
                {
                    detecter.FlagsHandler.IsPlayerVisible = true;
                    break;
                }
                yield return new WaitForSeconds(checkIfInRangeTimer);
            }
        }

    }
}