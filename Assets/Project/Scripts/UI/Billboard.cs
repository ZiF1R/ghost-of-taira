using UnityEngine;

public class Billboard : MonoBehaviour
{

    // private void Start()
    // {
    //     if (_camera == null)
    //         _camera = Camera.main;
    // }

    // private void LateUpdate()
    // {
    //     if (_camera != null)
    //         transform.LookAt(transform.position + _camera.transform.forward);
    // }

	public Transform target;
    [SerializeField] private Camera _camera;
	[SerializeField] private Vector3 _offset;

	void LateUpdate()
	{
		transform.position = _camera.WorldToScreenPoint(target.position + _offset);
	}
}
