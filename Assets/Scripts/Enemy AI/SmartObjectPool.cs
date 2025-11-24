using System.Collections;
using UnityEngine;

public class SmartObjectPool : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] GameObject youWinUI;
    [SerializeField] GameObject gamePauseUI;
 
    [SerializeField] [Range(0, 50)] int poolSize = 7;
    [SerializeField] [Range(0.1f, 30f)] float spawnTimer = 1f;

    [SerializeField] int totalToSpawn = 30;
    int enemiesSpawned = 0;

    GameObject[] pool;

    private void Awake()
    {
        Time.timeScale = 1;
        PopulatePool();
    }

    private void Start()
    {
        StartCoroutine(EnemySpawner());
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Time.timeScale = 0;
            gamePauseUI.SetActive(true);
        }

        if (enemiesSpawned >= totalToSpawn && AllEnemiesInactive())
        {
            Time.timeScale = 0;
            youWinUI.SetActive(true);
        }
    }

    void PopulatePool()
    {
        pool = new GameObject[poolSize];

        for (int i = 0; i < pool.Length; i++)
        {
            pool[i] = Instantiate(enemyPrefab, transform);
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
                // Spawn at X = 0, Y = 0, Z = random (0 to 140) in steps of 10
                float zPos = 10f * Random.Range(0, 15); // 0, 10, 20, ..., 140
                Vector3 spawnPos = new Vector3(0f, 0f, zPos);

                pool[j].transform.position = spawnPos;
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
            yield return new WaitForSeconds(spawnTimer);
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
