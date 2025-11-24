using UnityEngine;

public class Enemy : MonoBehaviour, IRewardable
{
    [SerializeField] EnemyData enemyData;

    Bank bank;

    void Start()
    {
        bank = FindObjectOfType<Bank>();
    }

    public void RewardGold()
    {
        if (bank == null) return;
        bank.Deposit(enemyData.goldReward);
    }

    public void StealGold()
    {
        if (bank == null) return;
        bank.Withdraw(enemyData.goldPenalty);
    }
}
