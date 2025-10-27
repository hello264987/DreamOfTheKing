using UnityEngine;

public class CharacterBase : MonoBehaviour
{
    public int maxHp;
    public IntVariable hp;
    public IntVariable defense;
    public IntVariable buffRound;
    public int CurrentHp { get => hp.currentValue; set => hp.SetValue(value); }
    public int MaxHp { get => hp.maxValue; }

    protected Animator animator;
    public bool isDead;
    public GameObject buff;
    public GameObject debuff;


    //力量有關
    public float baseStrength = 1f;
    private float strengthEffect = 0.5f;

    [Header(header: "廣播")]
    public ObjectEventSO characterDeadEvent;

    protected virtual void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        var VFXController = GetComponentInChildren<VFXController>();
        buff = VFXController.buff;
        debuff = VFXController.debuff;
    }

    protected virtual void Start()
    {
        hp.maxValue = maxHp;
        CurrentHp = MaxHp;
        buffRound.currentValue = buffRound.maxValue;

        ResetDefense();
    }

    protected virtual void Update()
    {
        //底下的isDead改變才改變，預設是活著
        animator.SetBool(name:"isDead", isDead);
    }

    public virtual void TakeDamage(int damage)
    {
        var currentDamage = (damage - defense.currentValue) >= 0 ? (damage - defense.currentValue) : 0;
        var currentDefense = (damage - defense.currentValue) >= 0 ? 0 : (defense.currentValue - damage);
        defense.SetValue(currentDefense);

        if (CurrentHp > currentDamage)
        {
            CurrentHp -= damage;
            //Debug.Log("currentHP" + CurrentHp);
            animator.SetTrigger(name: "hit");
        }
        else
        {
            CurrentHp = 0;
            //當前人物死亡
            isDead = true;
            characterDeadEvent.RaisEvent(this, this);
        }
    }

    public void UpdateDefense(int amount)
    {
        var valeue = defense.currentValue + amount;
        defense.SetValue(valeue);
    }

    public void ResetDefense()
    {
        defense.SetValue(valeue: 0);
    }

    public void HealHealth(int amount)
    {
        CurrentHp += amount;
        CurrentHp = Mathf.Min(CurrentHp, MaxHp);
        buff.SetActive(true);
    }

    public void SetupStrength(int round, bool isPositive)
    {
        if (isPositive)
        {
            float newStrength = baseStrength + strengthEffect;
            baseStrength = Mathf.Min(newStrength, 1.5f);
            buff.SetActive(true);
        }
        else
        {
            debuff.SetActive(true);
            baseStrength = 1 - strengthEffect;
        }

        var currentRound = buffRound.currentValue + round;

        if (baseStrength == 1)
            buffRound.SetValue(valeue: 0);
        else
            buffRound.SetValue(valeue: currentRound);
    }

    /// <summary>
    /// 回合轉換事件函數
    /// </summary>
    public void UpdateStrengthRound()
    {
        buffRound.SetValue(buffRound.currentValue - 1);
        if (buffRound.currentValue <= 0)
        {
            buffRound.SetValue(valeue: 0);
            baseStrength = 1;
        }
    }
}
