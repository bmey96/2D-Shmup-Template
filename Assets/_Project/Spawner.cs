using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private List<GameObject> _enemyPrefabs;

    public void SpawnEnemies()
    {
        Vector3 position = transform.position;

        for (int i = 0; i < _enemyPrefabs.Count; i++)
        {
            Instantiate(_enemyPrefabs[i], position, Quaternion.Euler(0, 0, -180));

            position += Vector3.right * 50;
        }

        Destroy(this.gameObject);
    }
}
