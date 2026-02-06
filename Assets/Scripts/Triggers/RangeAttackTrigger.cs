using FoxAndChiks.Constants;
using FoxAndChiks.Creatures;
using UnityEngine;

namespace FoxAndChiks.Triggers
{
    public class RangeAttackTrigger : MonoBehaviour
    {
        private Creature attacker;
        private void Start()
        {
            attacker = gameObject.GetComponentInParent<Creature>();
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.transform.CompareTag(ConstTags.PLAYER_TAG))
            {
                attacker.FlagsHandler.IsAttackingRange = true;
            }
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.transform.CompareTag(ConstTags.PLAYER_TAG))
            {
                attacker.FlagsHandler.IsAttackingRange = false;
            }
        }
    }
}
