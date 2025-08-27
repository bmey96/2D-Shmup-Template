using UnityEngine;

public class Powerup : MonoBehaviour
{
    [SerializeField] private float _healthValue = 5;
    [SerializeField] private bool _giveTriShot = false;
    [SerializeField] private bool _giveRapidFire = true;
    [SerializeField] private float _fireRate = 3;
    [SerializeField] private bool _isWinCondition = false;
    [SerializeField] private float _effectDuration = 15;

    [SerializeField] private AudioClip _pickupSound;

    public void Apply(Player player)
    {
        if (_isWinCondition)
        {
            GameManager.Instance.OnGameWin();
        }

        if (_giveTriShot)
        {
            player.SetHasTriShot(true, _effectDuration);
        }

        if (_giveRapidFire)
        {
            player.SetHasRapidFire(true, _fireRate, _effectDuration);
        }

        if(_healthValue > 0)
        {
            player.GiveHealth(_healthValue);
        }

        GameManager.Instance.PlaySoundAtPoint(_pickupSound, transform.position);

        Destroy(this.gameObject);
    }
}
