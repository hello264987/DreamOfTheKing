using System.Collections;
using Sirenix.OdinInspector;
using UnityEngine;

public class Enemy : CharacterBase
{
    public EnemyActionDataSO actionDataSO;
    public EnemyAction currentAction;

    protected Player player;

    public virtual void OnPlayerTurnBegin()
    {
        var randomIndex = Random.Range(minInclusive: 0, actionDataSO.actions.Count);
        currentAction = actionDataSO.actions[randomIndex];
        player = GameObject.FindGameObjectWithTag(tag: "Player").GetComponent<Player>();
    }

    public virtual void OnEnemyTurnBegin()
    {
        ResetDefense();
        switch (currentAction.effect.targetType)
        {
            case EffectTargetType.Self:
                Skill();
                break;
            case EffectTargetType.Target:
                Attack();
                break;
            case EffectTargetType.ALL:
                break;
        }
    }

    public virtual void Skill()
    {
        // animator.SetTrigger(name: "skill");
        // currentAction.effect.Execute(this, this);
        StartCoroutine(ProcessDelay("skill"));
    }

    [Button]
    public virtual void Attack()
    {
        // animator.SetTrigger(name: "attack");
        // currentAction.effect.Execute(this, player);
        StartCoroutine(ProcessDelay("attack"));
    }
    
    IEnumerator ProcessDelay(string actionName)
    {
        animator.SetTrigger(actionName);
        yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(layerIndex: 0).normalizedTime % 1.0f > 0.6f
                                        && !animator.IsInTransition(layerIndex: 0)
                                        && animator.GetCurrentAnimatorStateInfo(layerIndex: 0).IsName(actionName));

        if (actionName == "attack")
            currentAction.effect.Execute(this, player);
        else
            currentAction.effect.Execute(this, this);
    }
}
