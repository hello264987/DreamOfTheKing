using UnityEngine;

public class Player : CharacterBase
{
    //所有IntVariable的文件不是用來設置實際數值，而是讀取數值，方便序列畫保存數據
    public IntVariable playerMana;
    public int maxMana;

    public int CurrentMana { get => playerMana.currentValue; set => playerMana.SetValue(value); }

    private void OnEnable()
    {
        playerMana.maxValue = maxMana;
        CurrentMana = playerMana.maxValue; //設置初始法力值
    }

    /// <summary>
    /// 監聽事件函數
    /// </summary>
    public void NewTurn()
    {
        CurrentMana = maxMana;
    }

    public void UpdateMana(int cost)
    {
        CurrentMana -= cost;
        if (CurrentMana <= 0)
            CurrentMana = 0;
    }

    public void NewGame()
    {
        CurrentHp = MaxHp;
        isDead = false;
        buffRound.currentValue = buffRound.maxValue;
        NewTurn();
    }
}
