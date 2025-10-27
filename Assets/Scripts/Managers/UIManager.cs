using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header(header: "面板")]
    public GameObject gameplayPanel;
    public GameObject gameWinPanel;
    public GameObject gameOverPanel;
    public GameObject PickCardPanel;

    public void OnLoadRoomEvent(object data)
    {
        Room currentRoom = (Room)data;

        switch (currentRoom.roomData.roomType)
        {
            case RoomType.MinorEnemy:
            case RoomType.EliteEnemy:
            case RoomType.Boss:
                gameplayPanel.SetActive(value: true);
                break;
            case RoomType.Shop:
                break;
            case RoomType.Treasure:
                break;
            case RoomType.RestRoom:
                break;
        }
    }

    /// <summary>
    /// Loadmap Event/ load menu
    /// </summary>
    public void HideAllPanels()
    {
        gameplayPanel.SetActive(value: true);
        gameWinPanel.SetActive(value: true);
        gameOverPanel.SetActive(value: true);
    }

    public void OnGameWinEvent()
    {
        gameplayPanel.SetActive(value: false);
        gameWinPanel.SetActive(value: true);
    }

    public void OnGameOverEvent()
    {
        gameplayPanel.SetActive(value: false);
        gameOverPanel.SetActive(value: true);
    }

    public void OnPickCardEvent()
    {
        PickCardPanel.SetActive(value: true);
    }

    public void OnFinishPickCardEvent()
    {
        PickCardPanel.SetActive(false);
    }
}
