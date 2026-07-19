using UnityEngine;

[AddComponentMenu("_Game/Services/Logging")]
public class Logger : MonoBehaviour
{
	[Header("Settings")]
	[SerializeField]
	bool _showLogs = false;

	[SerializeField]
	string _prefix = "Unknown";

	[SerializeField]
	Color _color = Color.white;

	public void Log(object message, Object sender = null, bool show = true)
	{
		if (_showLogs && show)
		{
			Debug.Log($"{_prefix}: {message}", sender);
		}
	}
}
