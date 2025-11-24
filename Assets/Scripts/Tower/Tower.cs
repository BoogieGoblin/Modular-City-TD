using UnityEngine;

public class Tower : MonoBehaviour, ITowerPlacer
{
    [SerializeField] TowerData towerData;

    public bool CreateTower(Vector3 position)
    {
        Bank bank = FindObjectOfType<Bank>();
        if (bank == null || towerData == null) return false;

        if (bank.CurrentBalance >= towerData.towerCost)
        {
            Instantiate(gameObject, position, Quaternion.identity);
            bank.Withdraw(towerData.towerCost);
            return true;
        }

        return false;
    }
}
