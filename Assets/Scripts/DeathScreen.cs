using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class DeathScreen : MonoBehaviour
{
    public GameObject DeathPanel;
    public TextMeshProUGUI ScoreText;
    public static DeathScreen Instance;
    void Awake()
    {
        Instance = this;

        if (DeathPanel != null)
            DeathPanel.SetActive(false); 
    }
    public void GameOver()
    {
        DeathPanel.SetActive(true); 
        ShowScore(RingGenerator.Score);
        Time.timeScale = 0f; 
    }
    public void Restart()
    {
        Time.timeScale = 1f; 
        RingGenerator.Score = 0;    
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    void ShowScore(int Score)
    {
        ScoreText.text="Score: "+Score.ToString();
        
    }

    public void GoHome()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene("StartScene");
    }
}