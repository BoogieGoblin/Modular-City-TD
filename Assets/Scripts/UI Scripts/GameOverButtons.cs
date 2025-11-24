using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverButtons : MonoBehaviour
{
    public void RestartBtn()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void MainMenuBtnn()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }

    public void NextBtn()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(2);
    }
}
