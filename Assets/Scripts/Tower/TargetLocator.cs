using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetLocator : MonoBehaviour, ITower
{
    [SerializeField] Transform weapon;
    [SerializeField] ParticleSystem projectileParticles;
    [SerializeField] TowerData towerData;

    [SerializeField] AudioSource audSource;
    [SerializeField] AudioClip gunShotAud;
    private Coroutine fireSoundLoop;

    private Transform target;

    public void Initialize(TowerData data)
    {
        towerData = data;

        if (projectileParticles != null)
        {
            var emission = projectileParticles.emission;
            emission.rateOverTime = new ParticleSystem.MinMaxCurve(towerData.fireRate);
        }

        // Assign damage to the projectile
        ProjectileDamage damageComp = projectileParticles.GetComponent<ProjectileDamage>();
        if (damageComp != null)
        {
            damageComp.SetDamage(towerData.damage);
        }
    }


    void Update()
    {
        if (towerData == null) return;

        FindClosestTarget();
        AimWeapon();
    }

    void FindClosestTarget()
    {
        Enemy[] enemies = FindObjectsOfType<Enemy>();
        Transform closestTarget = null;
        float closestDistance = Mathf.Infinity;

        foreach (Enemy enemy in enemies)
        {
            float distance = Vector3.Distance(transform.position, enemy.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestTarget = enemy.transform;
            }
        }

        target = closestTarget;
    }

    void AimWeapon()
    {
        if (target == null) return;

        float distanceToTarget = Vector3.Distance(transform.position, target.position);
        weapon.LookAt(target);

        bool inRange = target.gameObject.activeInHierarchy && distanceToTarget <= towerData.towerRange;
        Attack(inRange);
    }

    public void Attack(bool isActive)
    {
        var emission = projectileParticles.emission;

        if (target == null || !target.gameObject.activeInHierarchy)
        {
            emission.enabled = false;
            projectileParticles.Stop();

            if (fireSoundLoop != null)
            {
                StopCoroutine(fireSoundLoop);
                fireSoundLoop = null;
            }

            return;
        }

        emission.enabled = isActive;

        if (isActive)
        {
            if (!projectileParticles.isPlaying)
            {
                projectileParticles.Play();
            }

            if (fireSoundLoop == null)
            {
                fireSoundLoop = StartCoroutine(PlayGunSoundLoop());
            }
        }
        else
        {
            projectileParticles.Stop();

            if (fireSoundLoop != null)
            {
                StopCoroutine(fireSoundLoop);
                fireSoundLoop = null;
            }
        }
    }

    IEnumerator PlayGunSoundLoop()
    {

        float audInterval = 54f / towerData.fireRate;

        while (true)
        {
            if (audSource != null)
            {
                audSource.PlayOneShot(gunShotAud);
            }
            yield return new WaitForSeconds(audInterval);
        }
    }




    // Required by ITower interface — no logic change
    public void AimAt(Transform newTarget)
    {
        // This method is only here to satisfy the interface.
        // You can leave it empty if not used elsewhere.
    }
}
