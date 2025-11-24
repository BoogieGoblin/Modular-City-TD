using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AoETower : MonoBehaviour
{
    [Header("Tower Setup")]
    [SerializeField] TowerData towerData;
    [SerializeField] Transform weapon;

    [Header("Targeting")]
    [SerializeField] LayerMask enemyLayer;
    [SerializeField] ParticleSystem fireEffect;

    float fireCooldown = 0f;

    void Update()
    {
        fireCooldown -= Time.deltaTime;
        Collider[] enemiesInRange = Physics.OverlapSphere(transform.position, towerData.towerRange, enemyLayer);

        if (enemiesInRange.Length > 0 && fireCooldown <= 0f)
        {
            AimAt(enemiesInRange[0].transform);
            FireAOE(enemiesInRange);
            fireCooldown = 1f / towerData.fireRate;
        }
    }

    void AimAt(Transform target)
    {
        if (weapon != null && target != null)
        {
            weapon.LookAt(target);
        }
    }

    void FireAOE(Collider[] targets)
    {
        // Optional visual effect
        if (fireEffect != null && !fireEffect.isPlaying)
        {
            fireEffect.Play();
        }

        foreach (Collider targetCollider in targets)
        {
            float dist = Vector3.Distance(transform.position, targetCollider.transform.position);
            if (dist <= towerData.aoeRadius)
            {
                IDamageable damageable = targetCollider.GetComponent<IDamageable>();
                if (damageable != null)
                {
                    damageable.TakeDamage(towerData.aoeDamage);
                }
            }
        }
    }

    // Debug visualization in editor
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, towerData.towerRange);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, towerData.aoeRadius);
    }
}
