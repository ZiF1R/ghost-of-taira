using UnityEngine;

public class Billboard : MonoBehaviour
{
    [SerializeField] private Camera _camera;

    private void Start()
    {
        if (_camera == null)
            _camera = Camera.main;
    }

    private void LateUpdate()
    {
        if (_camera != null)
            transform.LookAt(transform.position + _camera.transform.forward);
    }
}
