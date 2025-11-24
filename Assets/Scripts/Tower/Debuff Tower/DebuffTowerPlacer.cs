using UnityEngine;

public class DebuffTowerPlacer : MonoBehaviour, ITowerPlacer
{
    [SerializeField] int towerCost = 100;

    public bool CreateTower(Vector3 position)
    {
        Bank bank = FindObjectOfType<Bank>();
        if (bank == null || bank.CurrentBalance < towerCost) return false;

        Instantiate(gameObject, position, Quaternion.identity);
        bank.Withdraw(towerCost);
        return true;
    }
}
