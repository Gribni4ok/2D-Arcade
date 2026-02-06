using FoxAndChiks.Fsm.States;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FoxAndChiks.Fsm
{
    public class FsmController
    {
        public object ControlledObject { get; private set; }
        public FsmState CurrentState { get; private set; }

        private Dictionary<Type, FsmState> states = new();

        public FsmController(object obj)
        {
            ControlledObject = obj;
            // Ищем все интерфейсы, которые реализуют IFsmState<>
            var objType = ControlledObject.GetType();
            var fsmStateTypes = objType.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IFsmState<>))
                .Select(i => i.GetGenericArguments()[0])
                .ToList();
            // Заполнение словаря состояний на основании данных из fsmStateTypes
            foreach (var fsmStateType in fsmStateTypes)
            {
                FsmState state = (FsmState)Activator.CreateInstance(fsmStateType, new object[] { this });
                states.Add(fsmStateType, state);
            }
        }
        public void SetState<T>() where T : FsmState
        {
            var newStateType = typeof(T);
            if (CurrentState != null && CurrentState.GetType() == newStateType) return;
            if (states.TryGetValue(newStateType, out var newState))
            {
                var nextState = (IFsmState<T>)ControlledObject;
                if (nextState != null)
                {
                    if (CurrentState != null)
                    {
                        // Получаем через приведённый тип CurrentState метод из интерфейса IFsmState<CurrentState>
                        var activateMethod = CurrentState.GenericType.GetMethod(nameof(IFsmState<FsmState>.ExitFsmState));
                        if (activateMethod != null)
                        {
                            activateMethod.Invoke(ControlledObject, new object[] { CurrentState });
                        }
                    }
                    CurrentState = newState;
                    nextState.StartFsmState((T)newState);
                }
            }
        }
        public void Update<T>() where T : FsmState
        {
            if (CurrentState == null)
                return;
            var temp1 = (IFsmState<T>)ControlledObject;
            temp1.UpdateFsmState((T)CurrentState);
        }
    }
}
