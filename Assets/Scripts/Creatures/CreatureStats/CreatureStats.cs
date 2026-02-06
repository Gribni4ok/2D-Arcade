using System.Collections.Generic;
using UnityEngine;

namespace FoxAndChiks.Creatures.Stats
{
    [CreateAssetMenu(menuName = "Stats/Creature Stats")]
    public class CreatureStats : ScriptableObject
    {
        //
        // Сделать статы через Dictionary и сделать кастомный UI для эдитора
        //
        [SerializeField]
        [HideInInspector]
        private SerializableDictionary<CreatureStatType, float> stats;
        public List<CreatureStatType> GetStatTypes()
        {
            if (stats.Keys == null)
                return new List<CreatureStatType>();
            return new List<CreatureStatType>(this.stats.Keys);
        }
        public void UpdateStat(CreatureStatType type, float value)
        {
            if (!stats.ContainsKey(type))
                return;
            stats[type] = value;
        }
        public bool GetStatValue(CreatureStatType type, out float value)
        {
            value = 0f;
            if (!stats.ContainsKey(type))
                return false;
            value = stats[type];
            return true;
        }
        public void AddStat(CreatureStatType type)
        {
            if (stats.ContainsKey(type))
                return;
            stats.Add(type, 0f);
        }
        public void RemoveStat(CreatureStatType type)
        {
            if (!stats.ContainsKey(type))
                return;
            stats.Remove(type);
        }
        public bool TryGetStatValue(CreatureStatType statType, out float stat)
        {
            if (stats.ContainsKey(statType))
            {
                stat = stats[statType];
                return true;
            }
            else
            {
                stat = 0f;
                return false;
            }
        }
    }

    public enum CreatureStatType
    {
        Speed,
        WanderRange,
        AttackStrength,
        TimeBtwAttacks,
        Visibility,
        RunMultiplicator
    }
}