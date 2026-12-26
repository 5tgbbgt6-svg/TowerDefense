using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    public class EnemyGroup
    {
        public string groupName = "Группа врагов";
        public GameObject enemyPrefab;
        public int count = 5;
        public float spawnInterval = 0.2f;
        public float delayAfterGroup = 3f; // Пауза ПОСЛЕ последнего врага в этой группе
    }

    public Transform spawnPoint;
    public Transform[] waypoints;
    public List<EnemyGroup> enemyGroups = new List<EnemyGroup>();

    void Start()
    {
        StartCoroutine(SpawnWaves());
    }

    IEnumerator SpawnWaves()
    {
        foreach (EnemyGroup group in enemyGroups)
        {
            for (int i = 0; i < group.count; i++)
            {
                SpawnEnemy(group.enemyPrefab);

                // Ждем интервал только если это НЕ последний враг в группе
                if (i < group.count - 1)
                {
                    yield return new WaitForSeconds(group.spawnInterval);
                }
            }

            // Сразу после последнего врага ждем паузу перед следующей группой
            if (group.delayAfterGroup > 0)
            {
                yield return new WaitForSeconds(group.delayAfterGroup);
            }
        }
    }

    void SpawnEnemy(GameObject prefabToSpawn)
    {
        if (prefabToSpawn == null) return;

        GameObject newEnemy = Instantiate(prefabToSpawn, spawnPoint.position, Quaternion.identity);
        EnemyMovement enemyMovement = newEnemy.GetComponent<EnemyMovement>();

        if (enemyMovement != null)
        {
            enemyMovement.waypoints = waypoints;
        }
    }
}
