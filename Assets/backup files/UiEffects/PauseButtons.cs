using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseButtons : MonoBehaviour
{
    public GameObject PausePanel;

    public void PauseGame()
    {
        Debug.Log("Pause Button has been pressed");
        PausePanel.SetActive(true);
        Time.timeScale = 0f; 
    }

    public void ResumeGame()
    {
        PausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void GoHome()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene("StartScene");
    }
}