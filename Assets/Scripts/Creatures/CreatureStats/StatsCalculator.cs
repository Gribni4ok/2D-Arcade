using System.Collections.Generic;

namespace FoxAndChiks.Creatures.Stats
{
    public class StatsCalculator
    {
        private float minValue;
        private float statValue = 0;
        private float baseSum = 0;
        private float multSum = 1;
        private List<Modifier> modifiers = new();
        public StatsCalculator(ModifiersController controller, CreatureStatType statType)
        {
            controller.CreatureStats.TryGetStatValue(statType, out statValue);
            Modifier baseMod = new Modifier(this.statValue);
            baseMod.IsDeletable = false;
            AddModifier(baseMod);
            minValue = this.statValue * 0.35f;

        }
        public float GetStatValue()
        {
            if (statValue < minValue) return minValue;
            return statValue;
        }
        public bool IsEmpty()
        {
            return (modifiers.Count == 0);
        }
        public void AddModifier(Modifier mod)
        {
            if (modifiers.Contains(mod)) return;
            modifiers.Add(mod);
            if (mod.IsMultiplicator)
            {
                multSum += mod.Value;
                RecalculateMultSum(mod.Value);
            }
            else
            {
                baseSum += mod.Value;
                RecalculateBaseSum(mod.Value);
            }
        }
        public void RemoveModifier(Modifier mod)
        {
            modifiers.Remove(mod);
            if (mod.IsMultiplicator)
            {
                multSum -= mod.Value;
                RecalculateMultSum(-mod.Value);
            }
            else
            {
                baseSum -= mod.Value;
                RecalculateBaseSum(-mod.Value);
            }
        }
        private void RecalculateMultSum(float diff)
        {
            diff *= baseSum;
            statValue += diff;
        }
        private void RecalculateBaseSum(float diff)
        {
            diff *= multSum;
            statValue += diff;
        }
    }
}