using System.Collections.Generic;
using UnityEngine;

namespace EnemyAI
{
    public class EnemyStateMachine : StateMachine
    {
        public enum EnemyStateType
        {
            Idle,
            Chase,
            Attack,
            Return
        }

        private Dictionary<EnemyStateType, IState> states = new Dictionary<EnemyStateType, IState>();

        public void AddState(EnemyStateType type, IState state)
        {
            if (!states.ContainsKey(type))
                states.Add(type, state);
        }

        public void ChangeState(EnemyStateType type)
        {
            if (states.TryGetValue(type, out IState newState))
            {
                ChangeState(newState);
            }
        }

        public IState GetState(EnemyStateType type)
        {
            if (states.TryGetValue(type, out IState state))
                return state;

            return null;
        }

        public void Initialize(EnemyStateType startType)
        {
            if (states.TryGetValue(startType, out IState startState))
            {
                Initialize(startState);
            }
        }
    }
}
