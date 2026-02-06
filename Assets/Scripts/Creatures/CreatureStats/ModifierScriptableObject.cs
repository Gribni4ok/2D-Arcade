using UnityEngine;

namespace FoxAndChiks.Creatures.Stats
{
    [CreateAssetMenu(menuName = "Stats/StatsModifier")]
    public class ModifierScriptableObject : ScriptableObject
    {
        [SerializeField]
        private CreatureStatType creatureStatType;
        [SerializeField]
        private Modifier modifier;
        public CreatureStatType CreatureStatType { get => creatureStatType; }
        public Modifier Modifier { get => modifier; }
    }
}