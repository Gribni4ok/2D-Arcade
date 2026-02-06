using FoxAndChiks.Creatures.AttackSkills;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FoxAndChiks
{
    public class AbilityController : MonoBehaviour
    {
        [SerializeField]
        private List<AttackSkill> skills;
        private HashSet<AttackSkill> skillsOnCooldown;

        //public bool IsSkillAvaliable()
        //{

        //}
        //public AttackSkill ActivateAvaliableSkill()
        //{

        //}
        private void SetSkillOnCooldown(AttackSkill skill)
        {
            if (skillsOnCooldown.Contains(skill)) return;
            StartCoroutine(SkillCooldown(skill));
        }
        private IEnumerator SkillCooldown(AttackSkill skill)
        {
            skillsOnCooldown.Add(skill);
            yield return new WaitForSeconds(skill.Cooldown);
            skillsOnCooldown.Remove(skill);
        }
    }
}
