using UnityEngine;

public class DynamicBackground : MonoBehaviour
{
    [SerializeField] private Transform _connectionPoint;
    [SerializeField] private GameObject _nextBackground;


    public void MoveToNextBackground()
    {
        if (_nextBackground != null)
        {
            _nextBackground.transform.position = _connectionPoint.position;

            this.gameObject.SetActive(true);
        }
    }
}
