using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    private GameManager _gameManager;

    [SerializeField] private Behaviour[] controlScripts;

    private void Awake()
    {
        if (_gameManager == null) _gameManager = FindObjectOfType<GameManager>();
    }

    private void Update()
    {
        if(_gameManager.IsPlaying())
        {
            EnablePlayerControls();
        }
        else
        {
            DisablePlayerControls();
        }
    }

    private void EnablePlayerControls()
    {
        foreach (var script in controlScripts)
        {
            script.enabled = true;
        }
    }
    private void DisablePlayerControls()
    {
        foreach (var script in controlScripts)
        {
            script.enabled = false;
        }
    }
}
