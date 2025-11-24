using UnityEngine;

[CreateAssetMenu(fileName = "NewTowerData", menuName = "Tower Defense/Tower Data")]
public class TowerData : ScriptableObject
{
    public float towerRange = 20f;
    public float fireRate = 1f;
    public int damage = 10;
    public int towerCost = 100;

    [Header("AoE Settings")]
    public float aoeRadius = 5f;
    public int aoeDamage = 10;
}
