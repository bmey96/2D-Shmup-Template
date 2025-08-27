using UnityEngine;

public class Structure : MonoBehaviour
{
    [SerializeField] private bool _isDestructible = true;
    [SerializeField] private float _health = 20;
    [SerializeField] private GameObject _dropPrefab;
    [SerializeField] private int _scoreValue = 100;
    [SerializeField] private GameManager _gameManager;

    [SerializeField] private bool _isWinCondition = false;

    public int scoreValue => _scoreValue;

    public void Damage(float damage)
    {
        if (!_isDestructible) return;

        _health -= damage;

        if(_health <= 0)
        {
            if (_isWinCondition)
            {
                GameManager.Instance.OnGameWin();
            }

            if (_dropPrefab != null)
            {
                Instantiate(_dropPrefab, transform.position, Quaternion.identity);
            }
            _gameManager.OnStructureDestroyed(this);
        }
    }
}
