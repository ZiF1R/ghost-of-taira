using System;
using UnityEngine;

namespace EnemyAI
{
    [RequireComponent(typeof(SphereCollider))]
    public class EnemyDetection : MonoBehaviour
    {
        public event Action<Transform> OnPlayerEnter;
        public event Action OnPlayerExit;

        public bool PlayerDetected { get; private set; }
        public Transform PlayerRef { get; private set; }

        private SphereCollider detectionCollider;

        private void Awake()
        {
            detectionCollider = GetComponent<SphereCollider>();
            detectionCollider.isTrigger = true;
        }

        private void Start()
        {
            EnemyController controller = GetComponentInParent<EnemyController>();
            if (controller != null && controller.data != null)
            {
                detectionCollider.radius = controller.data.detectionRange;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;

            PlayerDetected = true;
            PlayerRef = other.transform;
            OnPlayerEnter?.Invoke(PlayerRef);
        }

        private void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Player")) return;

            PlayerDetected = false;
            PlayerRef = null;
            OnPlayerExit?.Invoke();
        }
    }
}
