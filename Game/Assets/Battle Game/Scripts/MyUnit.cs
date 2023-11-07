using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(HPBar))]
[RequireComponent(typeof(HPBar))]
public class MyUnit : BattleUnit
{
    HPBar hpBar;
    // Start is called before the first frame update
    void Start()
    {
        health = 100;
        attack = 10;
        speed = 1.0f;

        maxHP = health;

        hpBar=GetComponent<HPBar>();
        animator.runtimeAnimatorController = (RuntimeAnimatorController)Resources.Load("My Unit Animator");
    }

    public void Damage()
    {
        Debug.Log("АјАн");
        hpBar.CurrentHP(health, maxHP);
        target.GetComponent<EnemyUnit>().Hit(attack);

    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("EnemyUnit"))
        {
            target = other;
            state = State.ATTACK;
        }
    }

    public override void Hit(float damage)
    {
        health -= damage;

        if (health <= 0)
        {
            state = State.DIE;
            target.GetComponent<EnemyUnit>().state = State.RUN;
        }
    }
}
