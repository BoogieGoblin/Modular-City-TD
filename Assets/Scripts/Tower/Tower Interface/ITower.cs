using UnityEngine;

public interface ITower
{
    void Initialize(TowerData data);
    void AimAt(Transform target);
    void Attack(bool isActive);
}
