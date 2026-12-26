using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private GameObject startText;
    [SerializeField] private GameObject gameOverPanel;

    public bool IsPlaying {  get; private set; }
    public bool IsGameOver { get; private set; }

    private int score;
    private void Awake()
    {
        instance = this;
    }
    public void StartGame()
    {
        IsPlaying = true;
        startText.SetActive(false);
    }
    public void AddScore()
    {
        score++;
        scoreText.text = score.ToString();
    }
    public void GameOver()
    {
        IsPlaying = false;
        IsGameOver = true;
        gameOverPanel.SetActive(true);
    }
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
