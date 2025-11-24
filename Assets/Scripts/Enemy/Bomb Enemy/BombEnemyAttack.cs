using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombEnemyAttack : MonoBehaviour, IAttacker
{
    private ITarget target;
    private IRewardable rewardable;

    [SerializeField] int damage = 30;
    [SerializeField] float deathDelay = 0.4f;

    [SerializeField] ParticleSystem explosionEffect; // Instead of GameObject
    [SerializeField] Transform explosionPoint;

    [SerializeField] AudioSource audSource;
    [SerializeField] AudioClip enemyAttackAud;


    void OnEnable()
    {
        if (explosionEffect != null)
        {
            explosionEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }

    private void Awake()
    {
        // Find the object with tag "Player" and get ITarget component
        GameObject targetObject = GameObject.FindGameObjectWithTag("Player");
        if (targetObject != null)
        {
            target = targetObject.GetComponent<ITarget>();
        }

        // Get IRewardable from this GameObject (usually implemented in Enemy.cs)
        rewardable = GetComponent<IRewardable>();
    }

    public void Attack()
    {
        if (explosionEffect != null)
        {
            // Move to explosionPoint if assigned
            if (explosionPoint != null)
            {
                explosionEffect.transform.position = explosionPoint.position;
            }

            explosionEffect.Play();
            
        }

        if (target != null)
        {
            target.TakeDamage(damage);
        }

        
        
        // Wait for the particle effect to finish before disabling? Optional:
        StartCoroutine(DisableAfterEffect());
    }

    void EnemyDie() 
    {
        gameObject.SetActive(false);
    }

    IEnumerator DisableAfterEffect()
    {
        if (explosionEffect != null)
        {
            yield return new WaitForSeconds(deathDelay);
        }

        Invoke("EnemyDie", deathDelay);
    }

    // Hooked to animation event or trigger
    public void EnemyAttackEvent()
    {
        audSource.PlayOneShot(enemyAttackAud);
        Attack();
    }
}
