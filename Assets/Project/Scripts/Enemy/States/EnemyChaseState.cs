using UnityEngine;

namespace EnemyAI.States
{
    public class EnemyChaseState : IState
    {
        private EnemyController controller;

        public EnemyChaseState(EnemyController controller)
        {
            this.controller = controller;
        }

        public void Enter()
        {
        }

        public void Update()
        {
            if (!controller.IsPlayerDetected || controller.playerTransform == null)
            {
                controller.StateMachine.ChangeState(EnemyStateMachine.EnemyStateType.Return);
                return;
            }

            float distanceToPlayer = controller.DistanceToPlayer;

            if (distanceToPlayer <= controller.data.attackRange)
            {
                controller.StateMachine.ChangeState(EnemyStateMachine.EnemyStateType.Attack);
                return;
            }

            if (distanceToPlayer >= controller.data.loseDistance)
            {
                controller.StateMachine.ChangeState(EnemyStateMachine.EnemyStateType.Return);
                return;
            }

            controller.Move(controller.playerTransform.position, controller.data.chaseSpeed);
            controller.FaceTarget(controller.playerTransform.position);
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
