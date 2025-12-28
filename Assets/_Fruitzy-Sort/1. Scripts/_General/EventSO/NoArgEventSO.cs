using System;
using UnityEngine;

namespace Phuc.Test
{
    [CreateAssetMenu(menuName = "Events/No Argument Event")]
    public class NoArgEventSO : ScriptableObject
    {
        private event Action Listener;
        public void Raise() => Listener?.Invoke();
        public void Register(Action action) => Listener += action;
        public void Unregister(Action action) => Listener -= action;
    }
}
