using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DebuffTower : MonoBehaviour
{
    [Header("Tower Setup")]
    [SerializeField] TowerData towerData;
    [SerializeField] Transform weapon;

    [Header("Debuff Settings")]
    [SerializeField] LayerMask enemyLayer;
    [SerializeField] float debuffDuration = 2f;

    [SerializeField] ParticleSystem fireEffect;

    float fireCooldown = 0f;
    HashSet<EnemyData> debuffedEnemies = new HashSet<EnemyData>();

    void Update()
    {
        fireCooldown -= Time.deltaTime;

        Collider[] enemiesInRange = Physics.OverlapSphere(transform.position, towerData.towerRange, enemyLayer);

        if (enemiesInRange.Length > 0 && fireCooldown <= 0f)
        {
            AimAt(enemiesInRange[0].transform);
            ApplyDebuff(enemiesInRange);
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

    void ApplyDebuff(Collider[] targets)
    {
        if (fireEffect != null && !fireEffect.isPlaying)
        {
            fireEffect.Play();
        }

        foreach (Collider col in targets)
        {
            EnemyMover mover = col.GetComponent<EnemyMover>();
            if (mover != null)
            {
                EnemyData data = GetEnemyData(mover);
                if (data != null && !debuffedEnemies.Contains(data))
                {
                    StartCoroutine(FreezeEnemy(data));
                }
            }
        }
    }

    EnemyData GetEnemyData(EnemyMover mover)
    {
        // Access private field via serialized inspector or modify EnemyMover to expose the data
        // Assuming you’ll set [SerializeField] public EnemyData enemyData in EnemyMover
        var enemyDataField = typeof(EnemyMover).GetField("enemyData", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        return enemyDataField?.GetValue(mover) as EnemyData;
    }

    IEnumerator FreezeEnemy(EnemyData data)
    {
        float originalSpeed = data.moveSpeed;
        data.moveSpeed = 0f;
        debuffedEnemies.Add(data);

        yield return new WaitForSeconds(debuffDuration);

        data.moveSpeed = originalSpeed;
        debuffedEnemies.Remove(data);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, towerData.towerRange);
    }
}
