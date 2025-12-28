using System;
using UnityEngine;

public class GenericArgEventSO<T> : ScriptableObject
{
    private event Action<T> Listeners;
    public void Raise(T val) => Listeners?.Invoke(val);
    public void Register(Action<T> action) => Listeners += action;
    public void Unregister(Action<T> action) => Listeners -= action;
}
[CreateAssetMenu(menuName = "ReactiveEvents/Booster Event")]
public class BoosterEventSO : GenericArgEventSO<EBooster> { }

[CreateAssetMenu(menuName = "ReactiveEvents/Int Event")]
public class IntEventSO : GenericArgEventSO<int> { }
