
using System;
using UnityEngine;

public class ReactiveEvent<T>
{
    private T value;
    public T Value 
    {
        get => value;
        set
        {
            if (!Equals(this.value, value))
            {
                this.value = value;
                Raise(value);
            }
        }
    }
    private event Action<T> Listeners;
    private void Raise(T val)
    {
        Listeners?.Invoke(val);
    }

    public void Register(Action<T> action)
    {
        Listeners += action;
        Raise(value);
    }

    public void Unregister(Action<T> action)
    {
        Listeners -= action;
    }
}


public class IntReactive : ReactiveEvent<int> { }
public class FloatReactive : ReactiveEvent<float> { }
