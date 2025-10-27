using System;
using UnityEngine;
using UnityEngine.UIElements;

public class GameplayPanel : MonoBehaviour
{
    [Header(header: "事件廣播")]
    public ObjectEventSO playerTurnEndEvent;
    private VisualElement rootElement;
    private Label energyAmountLabel, drawAmountLabel, discardAmountLabel, turnLabel;
    private Button endTurnButton;


    private void OnEnable()
    {
        rootElement = GetComponent<UIDocument>().rootVisualElement;
        //在這裡添加你的UI元素和事件處理程序
        energyAmountLabel = rootElement.Q<Label>(name: "EnergyAmount");
        drawAmountLabel = rootElement.Q<Label>(name: "DrawAmount");
        discardAmountLabel = rootElement.Q<Label>(name: "DiscardAmount");
        turnLabel = rootElement.Q<Label>(name: "TurnLabel");
        endTurnButton = rootElement.Q<Button>(name: "EndTurn");

        endTurnButton.clicked += OnEndTurnButtonClicked;

        drawAmountLabel.text = "0";
        discardAmountLabel.text = "0";
        energyAmountLabel.text = "0";
        turnLabel.text = "遊戲開始";
    }

    private void OnEndTurnButtonClicked()
    {
        playerTurnEndEvent.RaisEvent(value: null, this);
    }

    public void UpdateDrawDeckAmount(int amount)
    {
        drawAmountLabel.text = amount.ToString();
    }

    public void UpdateDiscardDeckAmount(int amount)
    {
        discardAmountLabel.text = amount.ToString();
    }

    public void UpdateEnergyAmounts(int amount)
    {
        energyAmountLabel.text = amount.ToString();
    }

    public void OnEnemyTurnBegin()
    {
        endTurnButton.SetEnabled(false);
        turnLabel.text = "敵方回合";
        turnLabel.style.color = new StyleColor(Color.red);
    }

    public void OnPlayerTurnBegin()
    {
        endTurnButton.SetEnabled(value: true);
        turnLabel.text = "玩家回合";
        turnLabel.style.color = new StyleColor(Color.white);
    }
}
