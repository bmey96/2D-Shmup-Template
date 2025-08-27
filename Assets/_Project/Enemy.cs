using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private bool _isWinCondition = false;
    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField] private Transform _projectileSpawnPoint;
    [SerializeField] private Player _player;
    [SerializeField] private Transform _enterTarget;
    [SerializeField] private float _health = 100;
    [SerializeField] private float _verticalPanningSpeed = 3;
    [SerializeField] private float _moveSpeed = 12;
    [SerializeField] private float _horizontalRange = 4; // Distance to move left/right from enter target
    [SerializeField] private float _strafeSpeed = .1f;
    [SerializeField] private int _scoreValue = 100;
    [SerializeField] private float _stayTime = 20;
    private bool _isLeaving = false;
    
    private bool _hasReachedEnterTarget = false;
    private float _lifeTimer = 0;
    private bool _isLerpingRight = true;
    private float _leaveTimer = 0;

    public int scoreValue => _scoreValue;

    private void Start()
    {
        _player = GameManager.Instance.player;
        _enterTarget = GameManager.Instance.enemyEnterTarget;
    }

    public void Damage(float damageAmount)
    {
        _health -= damageAmount;
        if(_health <= 0)
        {
            if (_isWinCondition)
            {
                GameManager.Instance.OnGameWin();
            }

            GameManager.Instance.OnEnemyKilled(this);
        }
    }
    
    private void HandleMove()
    {
        // Always move vertically
        transform.position += new Vector3(0, _verticalPanningSpeed, 0) * Time.deltaTime;
        
        if (!_hasReachedEnterTarget)
        {
            Vector3 direction = _enterTarget.position - transform.position;
            float distance = Vector3.Distance(transform.position, _enterTarget.position);
            transform.position += direction * _moveSpeed * Time.deltaTime;
            
            if(distance <= .1f)
            {
                _hasReachedEnterTarget = true;
            }
        }
        else
        {
            if (_isLeaving)
            {
                Vector3 direction = ((_enterTarget.position + Vector3.right * 20) - transform.position).normalized;

                transform.position += direction * 3 * Time.deltaTime;

                LookAt2D(transform, _enterTarget.position + Vector3.right * 20, Vector3.up);

                if(Vector3.Distance(transform.position, _enterTarget.position + Vector3.right * 20) < 1)
                {
                    Destroy(this.gameObject);
                }
            }

            else
            {

                // Handle left-right lerping
                if (_isLerpingRight)
                {
                    _lifeTimer += Time.deltaTime * _strafeSpeed;
                    if (_lifeTimer > 1)
                    {
                        _lifeTimer = 1;
                        _isLerpingRight = false;

                        Instantiate(_projectilePrefab, _projectileSpawnPoint.position, _projectileSpawnPoint.rotation);
                    }
                }
                else
                {
                    _lifeTimer -= Time.deltaTime * _strafeSpeed;
                    if (_lifeTimer < 0)
                    {
                        _lifeTimer = 0;
                        _isLerpingRight = true;

                        Instantiate(_projectilePrefab, _projectileSpawnPoint.position, _projectileSpawnPoint.rotation);
                    }
                }

                LookAt2D(transform, _player.transform.position, Vector3.up);

                // Fixed lerp - smooth left-right movement around enter target
                Vector3 leftPos = _enterTarget.position;
                Vector3 rightPos = _enterTarget.position + Vector3.right * _horizontalRange;
                Vector3 targetHorizontalPos = Vector3.Lerp(leftPos, rightPos, _lifeTimer);

                // Maintain current Y position (vertical movement) while lerping X position
                transform.position = new Vector3(targetHorizontalPos.x, transform.position.y, targetHorizontalPos.z);

                _leaveTimer += Time.deltaTime;

                if (_leaveTimer >= _stayTime)
                {
                    _isLeaving = true;
                }
            }

        }
    }
    
    private void Update()
    {
        HandleMove();
    }

    public static void LookAt2D(Transform transform, Vector3 targetPosition, Vector3 objectForward)
    {
        // Calculate direction to target
        Vector3 direction = (targetPosition - transform.position).normalized;

        // Get the angle of the direction to target
        float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Get the angle of the object's "forward" direction
        float forwardAngle = Mathf.Atan2(objectForward.y, objectForward.x) * Mathf.Rad2Deg;

        // Apply rotation to make the object's forward direction point toward target
        transform.rotation = Quaternion.AngleAxis(targetAngle - forwardAngle, Vector3.forward);
    }
}