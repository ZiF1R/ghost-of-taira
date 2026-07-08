using UnityEngine;

namespace EnemyAI.States
{
    public class EnemyAttackState : IState
    {
		[SerializeField] private WeaponData _weapon;
        private EnemyController _controller;
        private float _stateStartTime;
        private bool _hasDealtDamage;

        public EnemyAttackState(EnemyController controller)
        {
            this._controller = controller;
        }

        public void Enter()
        {
            _stateStartTime = Time.time;
            _hasDealtDamage = false;

            _controller.StopMovement();
            _controller.FaceTarget(_controller.playerTransform != null
                ? _controller.playerTransform.position
                : _controller.transform.position + _controller.transform.forward);

            if (_controller.animator != null)
                _controller.animator.SetTrigger(_controller.data.attackAnimationTrigger);
        }

        public void Update()
        {
            if (_controller.playerTransform == null)
            {
                _controller.StateMachine.ChangeState(EnemyStateMachine.EnemyStateType.Idle);
                return;
            }

            _controller.FaceTarget(_controller.playerTransform.position);

            float elapsed = Time.time - _stateStartTime;

            if (!_hasDealtDamage && elapsed >= _controller.data.attackWindUp)
            {
                DealDamage();
                _hasDealtDamage = true;
            }

            if (elapsed >= _controller.data.attackWindUp + _controller.data.attackRecovery)
            {
                if (_controller.IsPlayerDetected)
                    _controller.StateMachine.ChangeState(EnemyStateMachine.EnemyStateType.Chase);
                else
                    _controller.StateMachine.ChangeState(EnemyStateMachine.EnemyStateType.Idle);
            }
        }

        private void DealDamage()
        {
            if (_controller.playerTransform == null) return;

            float distance = _controller.DistanceToPlayer;
            if (distance > _controller.data.attackRange + 0.5f) return;

            IDamageable damageable = _controller.playerTransform.GetComponent<IDamageable>();
            if (damageable != null)
			{
                damageable.TakeDamage(DamageInfo.FromAttack(_weapon.LightAttack, _controller.gameObject));
			}
        }

        public void FixedUpdate()
        {
        }

        public void Exit()
        {
            if (_controller.animator != null)
                _controller.animator.ResetTrigger(_controller.data.attackAnimationTrigger);
        }
    }
}
