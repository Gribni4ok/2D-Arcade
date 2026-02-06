using System;
using System.Collections.Generic;
using System.Reflection;

namespace FoxAndChiks.Fsm.States
{
    public abstract class FsmState
    {
        protected readonly FsmController fsm;

        public static readonly Dictionary<Type, MethodInfo> GenericFsmUpdates = new();
        public Type GenericType { get; private set; }
        public FsmState(FsmController fsm)
        {
            this.fsm = fsm;
            if (!GenericFsmUpdates.ContainsKey(GetType()))
            {
                Type fsmType = fsm.GetType();
                var method = fsmType.GetMethod(nameof(fsm.Update));
                // Создаём обобщённый метод с указанным типом
                GenericFsmUpdates.Add(GetType(), method.MakeGenericMethod(GetType()));
            }

            GenericType = typeof(IFsmState<>).MakeGenericType(GetType());
        }
        public virtual void Enter() { }
        public virtual void Exit() { }
        public virtual void Update() { }
        public virtual void FixedUpdate() { }
    }
}