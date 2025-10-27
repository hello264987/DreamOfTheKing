using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;
using UnityEngine.ResourceManagement.AsyncOperations;

public class SceneLoadManger : MonoBehaviour
{
    private AssetReference currentScene;
    public AssetReference map;
    public AssetReference menu;

    private Vector2Int currentRoomVector;
    private Room currentRoom;

    [Header(header: "事件廣播")]
    public ObjectEventSO afterRoomLoadedEvent;
    public ObjectEventSO updateRoomEvent;

    private void Start()
    {
        currentRoomVector = Vector2Int.one * -1;
        LoadMenu();
    }

    /// <summary>
    /// �b�ж��[���ƥ󤤺�ť
    /// </summary>
    /// <param name="data"></param>
    public async void OnLoadRoomEvent(object data)
    {
        if (data is Room)
        {
            currentRoom = data as Room;

            var currentData = currentRoom.roomData;
            currentRoomVector = new(currentRoom.column, currentRoom.line);

            currentScene = currentData.sceneLoad;
        }

        await UnLoadSceneTask();
        //�[���ж�
        await LoadSceneTask();

        afterRoomLoadedEvent.RaisEvent(currentRoom, this);
    }

    private async Awaitable LoadSceneTask()
    {
        var s = currentScene.LoadSceneAsync(LoadSceneMode.Additive);
        await s.Task;

        if (s.Status == AsyncOperationStatus.Succeeded)
        {
            SceneManager.SetActiveScene(s.Result.Scene);
        }
    }

    private async Awaitable UnLoadSceneTask()
    {
        await SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene());
    }

    /// <summary>
    /// ��ť��^�ж����ƥ���
    /// </summary>
    public async void LoadMap()
    {
        await UnLoadSceneTask();
        if (currentRoomVector != Vector2Int.one * -1)
        {
            updateRoomEvent.RaisEvent(currentRoomVector, this);
        }
        currentScene = map;
        await LoadSceneTask();
    }

    public async void LoadMenu()
    {
        if (currentScene != null)
            await UnLoadSceneTask();
            
        currentScene = menu;
        await LoadSceneTask();
    }

}
