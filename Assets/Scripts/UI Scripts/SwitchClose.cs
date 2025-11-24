using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchClose : MonoBehaviour
{
    [SerializeField] GameObject switchIntro;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            Time.timeScale = 1;
            Destroy(gameObject);
        }
    }
}
