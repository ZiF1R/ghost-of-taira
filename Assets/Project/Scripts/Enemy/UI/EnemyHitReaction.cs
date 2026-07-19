using UnityEngine;

public class EnemyHitReaction : MonoBehaviour
{
    private static readonly int HitHash = Animator.StringToHash("Hit");

	[SerializeField] private CharacterHealth _health;
	[SerializeField] private Animator _enemyAnimator;
	[SerializeField] private EnemyController _controller;

	[SerializeField] private GameObject _hitVFX;
	[SerializeField] private AudioClip _hitAudio;

	void OnEnable()
	{
		_health.OnDamageReceived += OnDamageReceived;
	}

	void OnDisable()
	{
		_health.OnDamageReceived -= OnDamageReceived;
	}

	void OnDamageReceived(DamageInfo info)
	{
		_controller.StopMovement();
		_enemyAnimator.SetTrigger(HitHash);

		if (_hitAudio != null)
			PlaySoundEffect(info.HitPoint);

		if (_hitVFX != null && info.HitPoint != null)
			ShowVFX(info.HitPoint);
	}

	void ShowVFX(Vector3 hitPoint)
	{
		Instantiate(_hitVFX, hitPoint, Quaternion.identity);

		//* manual handle
		// vfx.GetComponent<ParticleSystem>().Play();
		// Destroy(vfx, 0.5f);
	}

	void PlaySoundEffect(Vector3 hitPoint)
	{
		AudioSource.PlayClipAtPoint(_hitAudio, hitPoint);
	}
}
