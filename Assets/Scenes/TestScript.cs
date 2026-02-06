using FoxAndChiks.Creatures.AttackSkills;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestScript : MonoBehaviour
{
    [SerializeField]
    private AttackSkill attack;
    [SerializeField]
    private Transform target;
    public List<AttackSkill> skillList;
    float timer = 0;
    private void Update()
    {
        if (timer <= 0)
        {
            attack.Attack(this, transform, target);
            timer = 2;
        }
        timer -= Time.deltaTime;
    }
}
