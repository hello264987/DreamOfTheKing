using System;
using UnityEngine;
using UnityEngine.UIElements;

public class GameWinPanel : MonoBehaviour
{
    private VisualElement rootElement;
    private Button pickCardButton;
    private Button backToMapButton;

    [Header("¨Æ¥ó¼s¼½")]
    public ObjectEventSO loadMapEvent;
    public ObjectEventSO PickCardEvent;

    private void Awake()
    {
        rootElement = GetComponent<UIDocument>().rootVisualElement;
        pickCardButton = rootElement.Q<Button>(name: "PickCardButton");
        backToMapButton = rootElement.Q<Button>(name: "BackToMapButton");

        backToMapButton.clicked += OnBackToMapButtonClicked;
        pickCardButton.clicked += OnPickCardButtonClicked;
    }

    private void OnPickCardButtonClicked()
    {
        PickCardEvent.RaisEvent(null, this);
    }

    private void OnBackToMapButtonClicked()
    {
        loadMapEvent.RaisEvent(null, this);
    }

    public void OnFinishPickCardEvent()
    {
        pickCardButton.style.display = DisplayStyle.None;
    }
}
