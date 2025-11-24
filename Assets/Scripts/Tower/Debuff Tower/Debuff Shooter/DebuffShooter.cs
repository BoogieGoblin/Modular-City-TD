// Attach this only to Debuff Tower's projectile prefab
using UnityEngine;

public class DebuffShooter : MonoBehaviour
{
    [SerializeField] float slowAmount = 0f;
    [SerializeField] float duration = 2f;

    void OnParticleCollision(GameObject other)
    {
        IDebuffable debuff = other.GetComponent<IDebuffable>();
        if (debuff != null)
        {
            debuff.ApplyDebuff(slowAmount, duration);
        }
    }
}
