using UnityEngine;

public class AoETowerPlacer : MonoBehaviour, ITowerPlacer
{
    [SerializeField] int towerCost = 150;

    public bool CreateTower(Vector3 position)
    {
        Bank bank = FindObjectOfType<Bank>();
        if (bank == null) return false;

        if (bank.CurrentBalance >= towerCost)
        {
            Instantiate(gameObject, position, Quaternion.identity);
            bank.Withdraw(towerCost);
            return true;
        }

        return false;
    }
}
