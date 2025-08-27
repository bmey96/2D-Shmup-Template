using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float _damage = 4;
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private float _verticalPanningSpeed = 3;
    [SerializeField] private float _movementSpeed = 3;
    [SerializeField] private GameObject _cam;
    [SerializeField] private float _health = 100;
    [SerializeField] private float _maxHealth = 100;

    [SerializeField] private Transform _projectileSpawnOrigin;
    [SerializeField] private Transform _projectileSpawnOriginLeft;
    [SerializeField] private Transform _projectileSpawnOriginRight;
    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _fireGunSound;
    [SerializeField] private bool _hasTriShot = true;
    [SerializeField] private bool _hasRapidFire = true;
    [SerializeField] private float _rapidFireRate = 1;
    private float _fireTimer = 0;
    private float _hasRapidFireDuration = 0;
    private float _hasTriShotDuration = 0;

    // Add these for better collision detection
    [SerializeField] private float _colliderRadius = 0.5f; // Adjust based on your collider size
    [SerializeField] private LayerMask _raycastLayers = -1; // What layers to check in raycasts

    public float health => _health;
    public float maxHealth => _maxHealth;
    public void Damage(float damage)
    {
        _health -= damage;

        GameManager.Instance.OnPlayerDamaged(this);
    }

    private void HandleMovement()
    {
        transform.position += Vector3.up * _verticalPanningSpeed * Time.deltaTime;

        _cam.transform.position += Vector3.up * _verticalPanningSpeed * Time.deltaTime;

        float horizontalMovement = Input.GetAxisRaw("Horizontal");
        float verticalMovement = Input.GetAxisRaw("Vertical");

        Vector3 move = new Vector3(horizontalMovement, verticalMovement, 0).normalized;

        // check
        RaycastHit2D raycast = Physics2D.Raycast(transform.position, move, .6f, _raycastLayers);

        if(raycast.collider != null)
        {
            if(raycast.transform.tag == "Bounds")
            {
                move = Vector3.zero;
            }
        }

        transform.position += move * _movementSpeed * Time.deltaTime;
    }

    private void FireProjectile()
    {
        // Fire the projectile in the middle
        Instantiate(_projectilePrefab, _projectileSpawnOrigin.position, _projectileSpawnOrigin.rotation).GetComponent<Projectile>().SetDamage(_damage);

        // If they have tri-shot ability fire two extra projectiles on the sides
        if (_hasTriShot)
        {
            Instantiate(_projectilePrefab, _projectileSpawnOriginLeft.position, _projectileSpawnOriginLeft.rotation).GetComponent<Projectile>().SetDamage(_damage);
            Instantiate(_projectilePrefab, _projectileSpawnOriginRight.position, _projectileSpawnOriginRight.rotation).GetComponent<Projectile>().SetDamage(_damage);
        }

        if (_audioSource != null && _fireGunSound != null)
        {
            _audioSource.PlayOneShot(_fireGunSound);
        }
    }

    private void HandleFiring()
    {

        // Player has trishot decrease the amount of time on it
        if (_hasTriShot)
        {
            _hasTriShotDuration -= Time.deltaTime;

            if (_hasTriShotDuration <= 0)
            {
                _hasRapidFireDuration = 0;

                _hasTriShot = false;
            }
        }

        if (_hasRapidFire)
        {
            _hasRapidFireDuration -= Time.deltaTime;

            if (_hasRapidFireDuration <= 0)
            {
                _hasRapidFireDuration = 0;

                _hasRapidFire = false;
            }
        }

        // If player does not have rapid-fire ability meaning can only do single shots..
        if (!_hasRapidFire)
        {

            // Fire when presses space key
            if (Input.GetKeyDown(KeyCode.Space))
            {
                if (_projectileSpawnOrigin != null && _projectilePrefab != null)
                {

                    FireProjectile();
                }
            }


        }

        // If player does have rapid-fire ability
        else
        {


            _fireTimer -= Time.deltaTime;

            // Allow them to keep firing while apace is held
            if (Input.GetKey(KeyCode.Space) && _fireTimer <= 0)
            {

                if (_projectileSpawnOrigin != null && _projectilePrefab != null)
                {
                    FireProjectile();

                    _fireTimer = _rapidFireRate;

                }

            }
        }

    }

    public void GiveHealth(float healthToGive)
    {
        float maxHealthToGive = maxHealth - health;

        if(healthToGive > maxHealthToGive)
        {
            _health = maxHealth;
        }
    }

    // Granting abilities
    public void SetHasRapidFire(bool hasRapidFire, float fireRate = .5f, float duration = 2)
    {
        _hasRapidFire = hasRapidFire;

        _rapidFireRate = fireRate;

        _hasRapidFireDuration = duration;
    }

    public void SetHasTriShot(bool hasTriShot, float duration = 2)
    {
        _hasTriShot = hasTriShot;

        _hasTriShotDuration = duration;
    }

    private void HandleCollisions()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 1);

        for (int i = 0; i < colliders.Length; i++)
        {
            Powerup powerUp = colliders[i].transform.GetComponent<Powerup>();

            if (powerUp != null)
            {
                powerUp.Apply(this);
            }

        }


    }
    private void Update()
    {
        HandleMovement();
        HandleCollisions();
        HandleFiring();
    }


}
