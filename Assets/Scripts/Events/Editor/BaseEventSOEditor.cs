using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

[CustomEditor(typeof(BaseEventSO<>))]
public class BaseEventSOEditor<T> : Editor
{
    private BaseEventSO<T> baseEventSO;

    private void OnEnable()
    {
        if (baseEventSO == null)
        {
            baseEventSO = target as BaseEventSO<T>;
        }
    }
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        EditorGUILayout.LabelField("訂閱數量" + GetListeners().Count);

        foreach (var listener in GetListeners())
        {
            EditorGUILayout.LabelField(listener.ToString()); //顯示監聽器的名稱
        }
    }

    private List<MonoBehaviour> GetListeners()
    {
        List<MonoBehaviour> Listeners = new();

        if (baseEventSO == null || baseEventSO.OnEventRaised == null)
        {
            return Listeners;
        }

        var subscribers = baseEventSO.OnEventRaised.GetInvocationList();

        foreach (var subscriber in subscribers)
        {
            var obj = subscriber.Target as MonoBehaviour;
            if (!Listeners.Contains(obj))
            {
                Listeners.Add(obj);
            }
        }

        return Listeners;
    }

}
