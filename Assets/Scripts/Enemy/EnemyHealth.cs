using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Enemy))]
public class EnemyHealth : MonoBehaviour, IDamageable
{
    [SerializeField] EnemyData enemyData;
    [SerializeField] Animator enemyAnim;
    [SerializeField] int difficultyRampEnemy = 1;
    [SerializeField] int resetHealth = 1;

    [SerializeField] AudioSource audSource;
    [SerializeField] AudioClip enemyDieAud;

    int currentHitPoints;
    float deathDelay = 0.5f;
    bool isDead = false;

    Enemy enemy;

    private void Awake()
    {
        enemyData.baseHitPoints = resetHealth;
    }

    void OnEnable()
    {
        currentHitPoints = enemyData.baseHitPoints;
        isDead = false;
    }

    private void Start()
    {
        
        enemy = GetComponent<Enemy>();
    }

    private void OnParticleCollision(GameObject other)
    {
        ProjectileDamage projectile = other.GetComponent<ProjectileDamage>();
        if (projectile != null)
        {
            TakeDamage(projectile.damageAmount);
        }
    }


    public void TakeDamage(int amount)
    {
        if (isDead) return;

        currentHitPoints -= amount;

        if (currentHitPoints <= 0)
        {
            isDead = true;
            enemy.RewardGold();
            EnemyDie();
        }
    }

    void EnemyDie()
    {
        audSource.PlayOneShot(enemyDieAud);
        enemyAnim.SetBool("IsWalking", false);
        enemyAnim.SetBool("IsDeath", true);
        Invoke(nameof(KhatamGayaEnemy), deathDelay);
    }

    void KhatamGayaEnemy()
    {
        gameObject.SetActive(false);
        currentHitPoints = enemyData.baseHitPoints;
        enemyData.baseHitPoints += difficultyRampEnemy; // runtime-only
    }
}
