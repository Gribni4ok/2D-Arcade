using FoxAndChiks.Creatures.AttackSkills;
using System.Collections.Generic;
using UnityEngine;

namespace FoxAndChiks.Creatures
{
    public abstract class Enemy : Creature
    {
        [SerializeField]
        protected List<AttackSkill> skillList;
    }
}
