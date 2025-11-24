using System.Collections.Generic;
using UnityEngine;

public class TowerAvoidance : MonoBehaviour
{
    [SerializeField] float avoidanceRadius = 5f;
    [SerializeField] float repulsionStrength = 10f;
    [SerializeField] LayerMask towerLayer;

    Vector3 currentAvoidanceOffset = Vector3.zero;

    public Vector3 GetAvoidanceOffset()
    {
        Collider[] towers = Physics.OverlapSphere(transform.position, avoidanceRadius, towerLayer);
        Vector3 avoidance = Vector3.zero;

        foreach (Collider tower in towers)
        {
            Vector3 directionAway = transform.position - tower.transform.position;
            float distance = directionAway.magnitude;

            if (distance > 0f)
            {
                float force = repulsionStrength / distance;
                avoidance += directionAway.normalized * force;
            }
        }

        currentAvoidanceOffset = avoidance;
        return currentAvoidanceOffset;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, avoidanceRadius);
    }
}
