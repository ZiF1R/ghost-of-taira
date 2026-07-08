using UnityEngine;

namespace EnemyAI.States
{
    public class EnemyReturnState : IState
    {
        private EnemyController controller;

        public EnemyReturnState(EnemyController controller)
        {
            this.controller = controller;
        }

        public void Enter()
        {
        }

        public void Update()
        {
            if (controller.IsPlayerDetected && controller.DistanceToPlayer < controller.data.detectionRange)
            {
                controller.StateMachine.ChangeState(EnemyStateMachine.EnemyStateType.Chase);
                return;
            }

            controller.Move(controller.StartPosition, controller.data.chaseSpeed);
            controller.FaceTarget(controller.StartPosition);

            float distanceToStart = Vector3.Distance(controller.transform.position, controller.StartPosition);
            if (distanceToStart < 0.5f)
            {
                controller.StateMachine.ChangeState(EnemyStateMachine.EnemyStateType.Idle);
            }
        }

        public void FixedUpdate()
        {
        }

        public void Exit()
        {
            controller.StopMovement();
        }
    }
}
