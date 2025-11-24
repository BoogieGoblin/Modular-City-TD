using System.Collections;
using UnityEngine;

[RequireComponent(typeof(IDebuffable))]
public class DebuffReceiver : MonoBehaviour
{
    [SerializeField] float debuffSpeed = 0f;
    [SerializeField] float debuffDuration = 2f;

    private IDebuffable debuffable;
    private Renderer enemyRenderer;
    private Color originalColor = Color.white;
    private bool isDebuffed = false;

    private void OnEnable()
    {
        isDebuffed = false;

        if (enemyRenderer != null)
        {
            enemyRenderer.material.color = originalColor;
        }
    }

    void Awake()
    {
        debuffable = GetComponent<IDebuffable>();
        enemyRenderer = GetComponentInChildren<Renderer>();

        if (enemyRenderer != null)
        {
            // Use instance to avoid modifying shared material
            enemyRenderer.material = new Material(enemyRenderer.material);
            originalColor = enemyRenderer.material.color;
        }
    }

    void OnParticleCollision(GameObject other)
    {
        // Only apply debuff if the particle has the "Debuff" tag
        if (!isDebuffed && other.CompareTag("Debuff"))
        {
            StartCoroutine(ApplyDebuffEffect());
        }
    }

    IEnumerator ApplyDebuffEffect()
    {
        isDebuffed = true;

        // Apply debuff to movement
        debuffable.ApplyDebuff(debuffSpeed, debuffDuration);

        // Change color to blue to indicate debuff
        if (enemyRenderer != null)
        {
            enemyRenderer.material.color = Color.blue;
        }

        yield return new WaitForSeconds(debuffDuration);

        // Reset color
        if (enemyRenderer != null)
        {
            enemyRenderer.material.color = originalColor;
        }

        isDebuffed = false;
    }
}
