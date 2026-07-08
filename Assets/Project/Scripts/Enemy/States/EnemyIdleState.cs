using UnityEngine;

namespace EnemyAI.States
{
    public class EnemyIdleState : IState
    {
        private EnemyController controller;
        private float enterTime;
        private int currentPatrolIndex;
        private bool isWaiting;
        private float waitTimer;

        public EnemyIdleState(EnemyController controller)
        {
            this.controller = controller;
        }

        public void Enter()
        {
            enterTime = Time.time;
            currentPatrolIndex = 0;
            isWaiting = true;
            waitTimer = 0f;

            controller.StopMovement();
        }

        public void Update()
        {
            if (controller.IsPlayerDetected)
            {
                controller.StateMachine.ChangeState(EnemyStateMachine.EnemyStateType.Chase);
                return;
            }

            if (controller.patrolPoints == null || controller.patrolPoints.Length == 0)
                return;

            Transform targetPoint = controller.patrolPoints[currentPatrolIndex];
            if (targetPoint == null) return;

            if (isWaiting)
            {
                controller.FaceTarget(targetPoint.position);
                waitTimer += Time.deltaTime;

                if (waitTimer >= controller.data.idleDuration)
                {
                    isWaiting = false;
                }
            }
            else
            {
                controller.Move(targetPoint.position, controller.data.chaseSpeed * 0.5f);

                float distance = Vector3.Distance(controller.transform.position, targetPoint.position);
                if (distance < 0.5f)
                {
                    currentPatrolIndex = (currentPatrolIndex + 1) % controller.patrolPoints.Length;
                    isWaiting = true;
                    waitTimer = 0f;
                    controller.StopMovement();
                }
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
