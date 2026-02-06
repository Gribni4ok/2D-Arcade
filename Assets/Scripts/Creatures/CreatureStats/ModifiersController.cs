using System.Collections.Generic;

namespace FoxAndChiks.Creatures.Stats
{
    public class ModifiersController
    {
        public CreatureStats CreatureStats { get; private set; }

        private Dictionary<CreatureStatType, StatsCalculator> calculators = new();
        public ModifiersController(CreatureStats creatureStats)
        {
            CreatureStats = creatureStats;
            foreach (CreatureStatType type in CreatureStats.GetStatTypes())
            {
                calculators.Add(type, new StatsCalculator(this, type));
            }
        }
        public void AddModifier(CreatureStatType stat, Modifier mod)
        {
            if (!calculators.ContainsKey(stat)) return;
            calculators[stat].AddModifier(mod);
        }
        public void RemoveModifier(CreatureStatType stat, Modifier mod)
        {
            calculators[stat].RemoveModifier(mod);
        }
        public bool GetStatValue(CreatureStatType statType, out float value)
        {
            if (calculators.ContainsKey(statType))
            {
                value = calculators[statType].GetStatValue();
                return true;
            }
            else
            {
                value = 0f;
                return false;
            }
        }
        public bool IsContainsStat(CreatureStatType stat)
        {
            return calculators.ContainsKey(stat);
        }
    }
}