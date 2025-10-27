using UnityEngine;

public class FinishRoom : MonoBehaviour
{
    public ObjectEventSO LoadMapEvent;

    private void OnMouseDown()
    {
        //ªð¦^¦a¹Ï
        LoadMapEvent.RaisEvent(null, this);
    }
}
