using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Player player;
    private Animator animator;

    private void Awake()
    {
        player = GetComponent<Player>();
        animator = GetComponentInChildren<Animator>();
    }

    private void OnEnable()
    {
        animator.Play(stateName: "sleep");
        animator.SetBool(name: "isSleep", value: true);
    }

    public void PlayerTurnBeginAnimator()
    {
        animator.SetBool(name: "isSleep", value: false);
        animator.SetBool(name: "isParry", value: false);
    }

    public void PlayerTurnEndAnitmation()
    {
        if (player.defense.currentValue > 0)
        {
            animator.SetBool("isParry", true);
        }
        else
        {
            animator.SetBool(name: "isSleep", value: true);
            animator.SetBool(name: "isParry", value: false);
        }
    }

    public void OnPlayCardEvent(object obj)
    {
        Card card = obj as Card;

        switch (card.cardData.cardType)
        {
            case CardType.Attack:
                animator.SetTrigger(name: "attack");
                break;
            case CardType.Defense:
            case CardType.Abilities:
                animator.SetTrigger(name: "skill");
                break;
        }
    }
}
