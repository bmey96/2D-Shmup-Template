using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] Player _player;
    [SerializeField] private Transform _enemyEnterTarget;
    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private TextMeshProUGUI _healthText;
    [SerializeField] private int _score = 0;

    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _winThemeSong;
    [SerializeField] private AudioClip _mainGameThemeSong;
    [SerializeField] private GameObject _gameWinScreen;
    [SerializeField] private GameObject _mainGameScreen;

    public Player player => _player;
    public Transform enemyEnterTarget => _enemyEnterTarget;
    public void OnEnemyKilled(Enemy enemy)
    {
        _score += enemy.scoreValue;
        _scoreText.text = "Score: " + _score;
        Destroy(enemy.gameObject);
    }

    public void OnStructureDestroyed(Structure structure)
    {
        _score += structure.scoreValue;
        _scoreText.text = "Score: " + _score;
        Destroy(structure.gameObject);
    }

    public void OnPlayerDamaged(Player player)
    {
        _healthText.text = player.health + "/" + player.maxHealth;
    }

    public void PlaySoundAtPoint(AudioClip audioClip, Vector2 position, bool is2D = true)
    {
        if (is2D)
        {

            GameObject gameObjectInstance = new GameObject();

            gameObjectInstance.transform.position = position;

            gameObjectInstance.AddComponent<AudioSource>();

            gameObjectInstance.GetComponent<AudioSource>().clip = audioClip;

            gameObjectInstance.GetComponent<AudioSource>().Play();

            Destroy(gameObjectInstance, audioClip.length);


        }
    }

    public void OnGameWin()
    {
        Time.timeScale = 0;

        _mainGameScreen.SetActive(false);

        _gameWinScreen.SetActive(true);

        if (_audioSource != null && _winThemeSong != null)
        {
            _audioSource.clip = _winThemeSong;

            _audioSource.Play();
        }
    }

    // Singleton Implementation
    private static GameManager _instance;
    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<GameManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("GameManager");
                    _instance = go.AddComponent<GameManager>();
                }
            }
            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }

        if(_audioSource != null && _mainGameThemeSong != null)
        {
            _audioSource.clip= _mainGameThemeSong;
            _audioSource.Play();
        }
    }
}