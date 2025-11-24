using UnityEngine;

[CreateAssetMenu(menuName = "Enemy/Enemy Data", fileName = "New EnemyData")]
public class EnemyData : ScriptableObject
{
    public int baseHitPoints = 5;
    public float moveSpeed = 1f;
    public int goldReward = 25;
    public int goldPenalty = 25;

    [HideInInspector] public int initialHitPoints;

    private void OnEnable()
    {
        // Save original value
        initialHitPoints = baseHitPoints;
    }

    public void ResetStats()
    {
        baseHitPoints = initialHitPoints;
    }
}
