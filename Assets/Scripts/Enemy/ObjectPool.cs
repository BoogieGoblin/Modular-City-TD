using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    [SerializeField] GameObject standardEnemyPrefab;
    [SerializeField] GameObject bombEnemyPrefab;
    [SerializeField] GameObject youWinUI;

    [SerializeField] GameObject gamePauseUI;

    [SerializeField] [Range(0, 50)] int poolSize = 7;
    [SerializeField] [Range(0.1f, 30f)] float SpawnTimer = 1f;

    [SerializeField] int totalToSpawn = 30;
    int enemiesSpawned = 0;

    GameObject[] pool;

    private void Awake()
    {
        Time.timeScale = 1;
        PopulatePool();
    }

    private void Update()
    {

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Time.timeScale = 0;
            gamePauseUI.SetActive(true);
        }
        // Show Win UI only when all enemies are spawned and all are inactive
        if (enemiesSpawned >= totalToSpawn && AllEnemiesInactive())
        {
            Time.timeScale = 0;
            youWinUI.SetActive(true);
        }
    }

    void Start()
    {
        StartCoroutine(EnemySpawner());
    }

    void PopulatePool()
    {
        pool = new GameObject[poolSize];

        for (int i = 0; i < pool.Length; i++)
        {
            // 20% chance to spawn bomb enemy
            GameObject prefabToUse = Random.value < 0.2f ? bombEnemyPrefab : standardEnemyPrefab;
            pool[i] = Instantiate(prefabToUse, transform);
            pool[i].SetActive(false);
        }
    }


    void EnableObjectInPool()
    {
        if (enemiesSpawned >= totalToSpawn)
            return;

        for (int j = 0; j < pool.Length; j++)
        {
            if (!pool[j].activeInHierarchy)
            {
                pool[j].SetActive(true);
                enemiesSpawned++;
                return;
            }
        }
    }

    IEnumerator EnemySpawner()
    {
        while (enemiesSpawned < totalToSpawn)
        {
            EnableObjectInPool();
            yield return new WaitForSeconds(SpawnTimer);
        }
    }

    bool AllEnemiesInactive()
    {
        foreach (Transform child in transform)
        {
            if (child.gameObject.activeInHierarchy)
                return false;
        }
        return true;
    }
}
