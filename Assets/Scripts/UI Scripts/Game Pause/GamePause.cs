using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GamePause : MonoBehaviour
{
    public void ResumeBtn()
    {
        Time.timeScale = 1;
        gameObject.SetActive(false);
    }

    public void MainMenuBtn()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }
}
