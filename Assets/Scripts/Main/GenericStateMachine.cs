using System;
using System.Collections.Generic;
using PTP.Core;

namespace PTP.Main
{
    internal sealed class GenericStateMachine<TBaseState> : IStateMachine<TBaseState> where TBaseState : IState
    {
        private readonly Dictionary<Type, TBaseState> _states = new();
        private TBaseState _currentState;

        public void AddState(TBaseState state)
            => _states.Add(state.GetType(), state);

        public void AddState<TState>(TState state) where TState : TBaseState
            => _states.Add(typeof(TState), state);

        public void SwitchState<TState>() where TState : IEnterableState, TBaseState
        {
            var (statesSwapped, oldState, newState) = SwapStates<TState>();

            if (!statesSwapped)
            {
                return;
            }

            (oldState as IExitableState)?.Exit();
            newState.Enter();
        }

        public void SwitchState<TState, TData>(TData data) where TState : IEnterableState<TData>, TBaseState
        {
            var (statesSwapped, oldState, newState) = SwapStates<TState>();

            if (!statesSwapped)
            {
                return;
            }

            (oldState as IExitableState)?.Exit();
            newState.Enter(data);
        }

        private (bool, TBaseState, TState) SwapStates<TState>() where TState : TBaseState
        {
            if (!_states.TryGetValue(typeof(TState), out var foundState)
                || foundState is not TState newState)
            {
                return (false, default, default);
            }

            var oldState = _currentState;
            _currentState = newState;

            return (true, oldState, newState);
        }
    }
}