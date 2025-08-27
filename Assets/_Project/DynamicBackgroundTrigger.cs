using UnityEngine;

public class DynamicBackgroundTrigger : MonoBehaviour
{
    private void HandleDynamicBackgroundDetection()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 1);

        if (colliders != null)
        {
            for (int i = 0; i < colliders.Length; i++)
            {
                DynamicBackground dynamicBackground = colliders[i].transform.GetComponent<DynamicBackground>();
                Spawner spawner = colliders[i].transform.GetComponent<Spawner>(); 

                if (dynamicBackground != null)
                {
                    dynamicBackground.MoveToNextBackground();
                }
                else if(spawner != null)
                {
                    spawner.SpawnEnemies();
                }
            }
        }
    }

    private void Update()
    {
        HandleDynamicBackgroundDetection();
    }
}
