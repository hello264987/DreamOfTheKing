using System.Collections.Generic;
using UnityEngine;

public class Room : MonoBehaviour
{
    public int column;
    public int line;
    public SpriteRenderer spriteRenderer;
    public RoomDataSO roomData;
    public RoomState roomState;
    public List<Vector2Int> linkTo = new();

    [Header(header: "廣播")]
    public ObjectEventSO LoadRoomEvent;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void OnMouseDown()
    {
        //Debug.Log("點到 2D 物件：");

        //處理點擊事件
        if (roomState == RoomState.Attainable)
        {
            LoadRoomEvent.RaisEvent(this, this);
        }
    }

    /// <summary>
    /// 外部創建房間時調用配置房間
    /// </summary>
    /// <param name="column"></param>
    /// <param name="line"></param>
    /// <param name="roomData"></param>
    public void SetupRoom(int column, int line, RoomDataSO roomData)
    {
        this.column = column;
        this.line = line;
        this.roomData = roomData;

        spriteRenderer.sprite = roomData.roomIcon;

        spriteRenderer.color = roomState switch
        {
            RoomState.Locked => new Color(r: 0.5f, g: 0.5f, b: 0.5f, a: 1f),
            RoomState.Visited => new Color(r: 0.5f, g: 0.8f, b: 0.5f, a: 0.5f),
            RoomState.Attainable => Color.white,
            _ => throw new System.NotImplementedException(),
        };
    }
}
