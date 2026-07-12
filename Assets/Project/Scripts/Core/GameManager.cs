using System.Collections;
using Microsoft.Unity.VisualStudio.Editor;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private CharacterHealth _playerHealth;
    [SerializeField] private float _restartDelay = 3f;
    // [SerializeField] private Image _fadeImage;
    // [SerializeField] private TMP_Text _deathText;

    private void Start()
    {
        if (_playerHealth != null)
        {
            _playerHealth.OnDeath += HandlePlayerDeath;
        }
    }

    private void HandlePlayerDeath()
    {
        StartCoroutine(DeathSequence());
    }

    private IEnumerator DeathSequence()
    {
        // if (_deathText != null) _deathText.gameObject.SetActive(true);
        
        yield return new WaitForSeconds(_restartDelay);
        
        // yield return StartCoroutine(FadeOutRoutine());
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
