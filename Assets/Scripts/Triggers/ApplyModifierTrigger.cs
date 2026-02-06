using FoxAndChiks.Creatures.Stats;
using UnityEngine;

namespace FoxAndChiks.Triggers
{
    public class ApplyModifierTrigger : MonoBehaviour
    {
        [SerializeField]
        private ModifierScriptableObject modifierInfo;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.TryGetComponent<IModifiable>(out var modifiable))
            {
                Modifier mod = new Modifier(modifierInfo.Modifier);
                modifiable.AddStatModifier(modifierInfo.CreatureStatType, mod);
            }
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.gameObject.TryGetComponent<IModifiable>(out var modifiable))
            {
                modifiable.RemoveStatModifier(modifierInfo.CreatureStatType, modifierInfo.Modifier);
            }
        }
    }
}