using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class MapGenerator : SerializedMonoBehaviour
{
    [Header(header: "地圖配置表")]
    public MapConfigSO mapConfig;
    [Header(header: "地圖配置表")]
    public MapLayoutSO mapLayout;
    [Header(header: "預制體")]
    public Room roomPrefab;
    public LineRenderer linePrefab;

    private float screenHeight;
    private float screenWidth;
    private float columnWidth;
    private Vector3 generatePoint;
    public float border;

    private List<Room> rooms = new();
    private List<LineRenderer> lines = new();

    public List<RoomDataSO> roomDataList = new();
    public Dictionary<RoomType, RoomDataSO> roomDataDict = new();



    private void Awake()
    {
        screenHeight = Camera.main.orthographicSize * 2;
        screenWidth = screenHeight * Camera.main.aspect;

        //間距
        columnWidth = screenWidth / (mapConfig.roomBlueprints.Count + 1);

        foreach (var roomData in roomDataList)
        {
            roomDataDict.Add(roomData.roomType, roomData);
        }
    }

    private void OnEnable()
    {
        if (mapLayout.mapRoomDataList.Count > 0)
        {
            LoadMap();
        }
        else
        {
            CreateMap();
        }
    }

    public void CreateMap()
    {
        //創建前一列房間列表
        List<Room> previousColumnRooms = new();

        for (int column = 0; column < mapConfig.roomBlueprints.Count; column++)
        {
            var blueprint = mapConfig.roomBlueprints[column];

            var amount = UnityEngine.Random.Range(blueprint.min, blueprint.max);

            var startHeight = screenHeight / 2 - screenHeight / (amount + 1);

            generatePoint = new Vector3(-screenWidth / 2 + border + columnWidth * column, startHeight, 0);

            var newPosition = generatePoint;

            //創建當前列房間列表
            List<Room> currentColumnRooms = new();

            var roomGapY = screenHeight / (amount + 1);

            //循環當前列的所有房間數量生成房間
            for (int i = 0; i < amount; i++)
            {
                //判斷為最後一列，Boss房間
                if (column == mapConfig.roomBlueprints.Count - 1)
                {
                    newPosition.x = screenWidth / 2 - border * 2;
                }
                else if (column != 0)
                {
                    newPosition.x = generatePoint.x + UnityEngine.Random.Range(-border / 2, border / 2);
                }

                newPosition.y = startHeight - roomGapY * i;
                //生成房間
                var room = Instantiate(roomPrefab, newPosition, Quaternion.identity, transform);
                RoomType newType = GetRandomRoomType(mapConfig.roomBlueprints[column].roomType);

                //設置只有第一列房間可以進入其他房間鎖
                if (column == 0)
                {
                    room.roomState = RoomState.Attainable;
                }
                else
                {
                    room.roomState = RoomState.Locked;
                }


                room.SetupRoom(column, i, GetRoomData(newType));
                rooms.Add(room);
                currentColumnRooms.Add(room);
            }

            //判斷當前列是否為第一列，如果不是則連接到上一列
            if (previousColumnRooms.Count > 0)
            {
                //創建兩個列表的房間連線
                CreateConnections(previousColumnRooms, currentColumnRooms);
            }
            previousColumnRooms = currentColumnRooms;
        }

        SaveMap();
    }

    private void CreateConnections(List<Room> column1, List<Room> column2)
    {
        //hash沒有重複的列表
        HashSet<Room> connectedColumn2Rooms = new();

        foreach (var room in column1)
        {
            var targetRoom = ConnectToRandomRoom(room, column2, check: false);
            connectedColumn2Rooms.Add(targetRoom);
        }

        //檢查確保column2中所有房間都有鍊接的房間
        foreach (var room in column2)
        {
            //如果有漏，反向連線
            if (!connectedColumn2Rooms.Contains(room))
            {
                ConnectToRandomRoom(room, column1, check: true);
            }
        }
    }

    private Room ConnectToRandomRoom(Room room, List<Room> column2, bool check)
    {
        Room targerRoom;

        targerRoom = column2[UnityEngine.Random.Range(minInclusive: 0, column2.Count)];
        if (check)
        {
            targerRoom.linkTo.Add(new(room.column, room.line));
        }
        else
        {
            room.linkTo.Add(new(targerRoom.column, targerRoom.line));
        }

        //創建房間之間的連線
        var line = Instantiate(linePrefab, transform);
        line.SetPosition(index: 0, room.transform.position);
        line.SetPosition(index: 1, targerRoom.transform.position);

        lines.Add(line);
        return targerRoom;
    }


    //重新生成地圖
    [ContextMenu(itemName: "ReGenerateRoom")]
    public void ReGenerateRoom()
    {
        foreach (var room in rooms)
        {
            Destroy(room.gameObject);
        }

        foreach (var line in lines)
        {
            Destroy(line.gameObject);
        }

        rooms.Clear();
        lines.Clear();

        CreateMap();
    }


    private RoomDataSO GetRoomData(RoomType roomType)
    {
        return roomDataDict[roomType];
    }

    private RoomType GetRandomRoomType(RoomType flags)
    {
        string[] options = flags.ToString().Split(separator: ',');

        string randomOption = options[UnityEngine.Random.Range(0, options.Length)];

        RoomType roomType = (RoomType)Enum.Parse(typeof(RoomType), randomOption);

        return roomType;
    }

    private void SaveMap()
    {
        mapLayout.mapRoomDataList = new();

        //添加所有已經生成的房間
        for (int i = 0; i < rooms.Count; i++)
        {
            var room = new MapRoomData()
            {
                posX = rooms[i].transform.position.x,
                posY = rooms[i].transform.position.y,
                colum = rooms[i].column,
                line = rooms[i].line,
                roomData = rooms[i].roomData,
                roomState = rooms[i].roomState,
                linkTo = rooms[i].linkTo
            };

            mapLayout.mapRoomDataList.Add(room);
        }

        mapLayout.LinePositionList = new();
        //添加所有連線
        for (int i = 0; i < lines.Count; i++)
        {
            var line = new LinePosition()
            {
                startPos = new SerializeVector3(lines[i].GetPosition(index: 0)),
                endPos = new SerializeVector3(lines[i].GetPosition(index: 1))
            };

            mapLayout.LinePositionList.Add(line);
        }
        Debug.Log(mapLayout.LinePositionList.Count);
    }

    private void LoadMap()
    {
        //讀取房間數據生成房間
        for (int i = 0; i < mapLayout.mapRoomDataList.Count; i++)
        {
            var newPos = new Vector3(mapLayout.mapRoomDataList[i].posX, mapLayout.mapRoomDataList[i].posY, z: 0);
            var newRoom = Instantiate(roomPrefab, newPos, Quaternion.identity, transform);
            newRoom.roomState = mapLayout.mapRoomDataList[i].roomState;
            newRoom.SetupRoom(mapLayout.mapRoomDataList[i].colum, mapLayout.mapRoomDataList[i].line, mapLayout.mapRoomDataList[i].roomData);
            newRoom.linkTo = mapLayout.mapRoomDataList[i].linkTo;
            rooms.Add(newRoom);
        }

        //讀取連線
        for (int i = 0; i < mapLayout.LinePositionList.Count; i++)
        {
            var line = Instantiate(linePrefab, transform);
            line.SetPosition(index: 0, mapLayout.LinePositionList[i].startPos.ToVector3());
            line.SetPosition(index: 1, mapLayout.LinePositionList[i].endPos.ToVector3());

            lines.Add(line);
        }
        
    }
}
