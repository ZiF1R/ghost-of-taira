using UnityEngine;

namespace EnemyAI
{
    public abstract class StateMachine : MonoBehaviour
    {
        protected IState currentState;

        public void Initialize(IState startState)
        {
            currentState = startState;
            currentState.Enter();
        }

        public void ChangeState(IState newState)
        {
            if (currentState != null)
                currentState.Exit();

            currentState = newState;

            if (currentState != null)
                currentState.Enter();
        }

        private void Update()
        {
            if (currentState != null)
                currentState.Update();
        }

        private void FixedUpdate()
        {
            if (currentState != null)
                currentState.FixedUpdate();
        }
    }
}
