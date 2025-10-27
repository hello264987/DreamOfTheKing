using System;
using UnityEngine;
using UnityEngine.UIElements;

public class GameOverPanel : MonoBehaviour
{
    private Button backToStartButton;
    public ObjectEventSO LoadMenuEvent;
    private void OnEnable()
    {
        GetComponent<UIDocument>().rootVisualElement.Q<Button>(name: "BackToStartButton").clicked += BackToStart;
    }

    private void BackToStart()
    {
        LoadMenuEvent.RaisEvent(value: null, this);
    }
}
