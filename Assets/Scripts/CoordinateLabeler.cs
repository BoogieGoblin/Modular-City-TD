using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

[ExecuteAlways]
[RequireComponent(typeof(TextMeshPro))]
public class CoordinateLabeler : MonoBehaviour
{
    [SerializeField] Color defaultColor = Color.white;
    [SerializeField] Color blockedColor = Color.gray;

    [HideInInspector] public bool showLabel = false;

    TextMeshPro label;
    Vector2Int coordinates;
    Waypoint waypoint;

    void Awake()
    {
        label = GetComponent<TextMeshPro>();
        waypoint = GetComponentInParent<Waypoint>();
        UpdateCoordinates();
        UpdateLabel();
    }

    void Update()
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            UpdateCoordinates();
            UpdateLabel();
            UpdateObjectName();
        }
#endif
        SetLabelColor();

        if (label != null)
        {
            label.enabled = showLabel;
        }
    }

    void UpdateCoordinates()
    {
        if (transform.parent == null) return;

        coordinates.x = Mathf.RoundToInt(transform.parent.position.x);
        coordinates.y = Mathf.RoundToInt(transform.parent.position.z);
    }

    void UpdateLabel()
    {
        if (label != null)
        {
            label.text = coordinates.x + "," + coordinates.y;
        }
    }

    void UpdateObjectName()
    {
        if (transform.parent != null)
        {
            transform.parent.name = coordinates.ToString();
        }
    }

    void SetLabelColor()
    {
        if (label == null || waypoint == null) return;

        label.color = waypoint.IsPlaceable ? defaultColor : blockedColor;
    }
}
