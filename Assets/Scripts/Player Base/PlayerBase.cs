using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBase : MonoBehaviour, ITarget
{
    [SerializeField] GameObject gameOverUi;
    [SerializeField] int baseHealth = 100;

    public HealthBar healthBar;

    private void Start()
    {
        healthBar.SetMaxHealth(baseHealth);
    }

    public void TakeDamage(int damage)
    {
        baseHealth -= damage;
        healthBar.SetHealth(baseHealth);

        if (baseHealth <= 0)
        {
            GameOverCondition();
        }
    }

    void GameOverCondition()
    {
        gameOverUi.SetActive(true);
        Time.timeScale = 0;
    }
}
