using UnityEngine;

public class ProjectileDamage : MonoBehaviour
{
    public int damageAmount = 10;

    public void SetDamage(int amount)
    {
        damageAmount = amount;
    }
}
