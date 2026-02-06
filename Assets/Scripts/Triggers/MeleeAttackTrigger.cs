using FoxAndChiks.Constants;
using FoxAndChiks.Creatures;
using UnityEngine;

namespace FoxAndChiks.Triggers
{
    public class MeleeAttackTrigger : MonoBehaviour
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
                attacker.FlagsHandler.IsAttackingMelee = true;
            }
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.transform.CompareTag(ConstTags.PLAYER_TAG))
            {
                attacker.FlagsHandler.IsAttackingMelee = false;
            }
        }
    }
}
