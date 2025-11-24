using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttack : MonoBehaviour, IAttacker
{
    private ITarget target;
    private IRewardable rewardable;

    [SerializeField] int damage = 15;

    [SerializeField] AudioSource audSource;
    [SerializeField] AudioClip enemyAttackAud;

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
        if (target != null)
        {
            target.TakeDamage(damage);
        }

        
    }

    // Hooked to animation event (e.g., called when punch lands)
    public void EnemyAttackEvent()
    {
        audSource.PlayOneShot(enemyAttackAud);
        Attack(); // Just call the interface method
    }
}
