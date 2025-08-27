using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float _speed = 8;
    [SerializeField] private float _lifeTime = 3;
    [SerializeField] private float _damage = 2;
    [SerializeField] private bool _damagesEnemy = true;

    private float _timeAlive = 0;

    private void HandleMovement()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, transform.forward, _speed * Time.deltaTime);

        if (hit.collider != null)
        {
            if (_damagesEnemy)
            {

                Enemy enemy = hit.transform.GetComponent<Enemy>();

                Structure structure = hit.transform.GetComponent<Structure>();

                if (enemy != null)
                {
                    enemy.Damage(_damage);

                    Destroy(this.gameObject);
                }
                else if(structure != null)
                {
                    structure.Damage(_damage);

                    Destroy(this.gameObject);
                }
            }
            else
            {
                Player player = hit.transform.GetComponent<Player>();

                if (player != null)
                {
                    player.Damage(_damage);

                    Destroy(this.gameObject);
                }
            }

        }

        transform.position += transform.up * _speed * Time.deltaTime;
    }

    public void SetDamage(float damage)
    {
        _damage = damage;
    }

    private void Update()
    {
        _timeAlive += Time.deltaTime;

        if(_timeAlive >= _lifeTime)
        {
            Destroy(this.gameObject);
        }
        HandleMovement();
    }
}
