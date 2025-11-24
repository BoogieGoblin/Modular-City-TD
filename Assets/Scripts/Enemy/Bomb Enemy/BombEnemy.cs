using UnityEngine;

[RequireComponent(typeof(Enemy))]
public class BombEnemy : MonoBehaviour
{
    [SerializeField] EnemyData enemyData;
    [SerializeField] Animator animator;
    [SerializeField] float explosionRadius = 3f;
    [SerializeField] LayerMask targetMask;
    [SerializeField] GameObject explosionEffect;
    [SerializeField] int explosionDamage = 50;

    Enemy enemy;
    bool hasExploded = false;

    private void Start()
    {
        enemy = GetComponent<Enemy>();
    }

    // Triggered when reaching the end of path
    public void Explode()
    {
        if (hasExploded) return;

        hasExploded = true;

        if (explosionEffect)
        {
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
        }

        // Damage all ITarget in radius
        Collider[] targets = Physics.OverlapSphere(transform.position, explosionRadius, targetMask);
        foreach (Collider target in targets)
        {
            ITarget hitTarget = target.GetComponent<ITarget>();
            if (hitTarget != null)
            {
                hitTarget.TakeDamage(30);
            }
        }

        enemy.StealGold(); // Optional: penalize player
        Destroy(gameObject); // suicide
    }

    // Call from animation or trigger zone
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Explode();
        }
    }
}
