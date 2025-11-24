using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchUI : MonoBehaviour
{
    [SerializeField] GameObject SwitchIntroUI;

    float activateDelay = 2f;
    // Start is called before the first frame update
    void Start()
    {
        Invoke("SwitchActivator", activateDelay);
    }

    void SwitchActivator()
    {
        Time.timeScale = 0;

        SwitchIntroUI.SetActive(true);
    }

    
}
