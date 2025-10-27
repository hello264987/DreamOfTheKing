using UnityEngine;
using UnityEngine.Events;

public class BaseEventSO<T> : ScriptableObject
{
    [TextArea]
    public string description;

    public UnityAction<T> OnEventRaised;
    public string LastSender;


    public void RaisEvent(T value, object sender)
    {
        OnEventRaised?.Invoke(value);
        LastSender = sender.ToString();
    }
}
