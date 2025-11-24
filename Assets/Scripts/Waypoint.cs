using UnityEngine;
using System.Collections.Generic;

public class Waypoint : MonoBehaviour
{
    [Header("Tower Settings")]
    [SerializeField] List<GameObject> towerPrefabs; // Tower prefabs (real)
    [SerializeField] List<GameObject> towerPreviewPrefabs; // Ghost preview prefabs

    [SerializeField] bool isPlaceable = true;

    [SerializeField] AudioSource audSource;
    [SerializeField] AudioClip towerPlacedAud;
    [SerializeField] AudioClip towerCantPlaceAud;

    private GameObject currentPreview;

    public bool IsPlaceable => isPlaceable;
    public static int SelectedTowerIndex = 0;

    void OnMouseEnter()
    {
        if (!isPlaceable || towerPreviewPrefabs == null || towerPreviewPrefabs.Count == 0)
            return;

        int index = Mathf.Clamp(SelectedTowerIndex, 0, towerPreviewPrefabs.Count - 1);
        GameObject previewPrefab = towerPreviewPrefabs[index];

        currentPreview = Instantiate(previewPrefab, transform.position, Quaternion.identity);

        // Disable functional scripts
        foreach (MonoBehaviour script in currentPreview.GetComponentsInChildren<MonoBehaviour>())
        {
            script.enabled = false;
        }

        // Stop any particle effects
        foreach (var ps in currentPreview.GetComponentsInChildren<ParticleSystem>())
        {
            ps.Stop();
        }
    }


    private void OnMouseExit()
    {
        if (currentPreview != null)
        {
            Destroy(currentPreview);
        }
    }

    private void OnMouseDown()
    {
        if (!isPlaceable || towerPrefabs == null || towerPrefabs.Count == 0)
            return;

        if (!isPlaceable)
        {
            audSource.PlayOneShot(towerCantPlaceAud);
        }

        int index = Mathf.Clamp(SelectedTowerIndex, 0, towerPrefabs.Count - 1);
        GameObject towerPrefab = towerPrefabs[index];

        ITowerPlacer placer = towerPrefab.GetComponent<ITowerPlacer>();
        if (placer == null) return;

        bool isPlaced = placer.CreateTower(transform.position);
        if (isPlaced)
        {
            audSource.PlayOneShot(towerPlacedAud);
            isPlaceable = false;
            if (currentPreview != null)
            {
                Destroy(currentPreview);
            }
        }
        else
        {
            audSource.PlayOneShot(towerCantPlaceAud);
        }
    }
}
