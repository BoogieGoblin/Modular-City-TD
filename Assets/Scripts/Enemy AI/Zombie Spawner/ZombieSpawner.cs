using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    [SerializeField] GameObject zombie1;
    [SerializeField] GameObject zombie2;

    float spawnDelay = 2f;

    private void Start()
    {
        Time.timeScale = 1;
        Invoke("SpawnFirst", spawnDelay);
    }

    void SpawnFirst()
    {
        zombie1.SetActive(true);
        Invoke("SpawnSecond", spawnDelay);
    }

    void SpawnSecond()
    {
        zombie2.SetActive(true);
    }


}