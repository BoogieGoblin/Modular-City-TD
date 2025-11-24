using UnityEngine;

public class TowerSelector : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            Waypoint.SelectedTowerIndex = 0; // Standard tower
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            Waypoint.SelectedTowerIndex = 1; // AoE tower
        }
        // Add more if needed
    }
}
