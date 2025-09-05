using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour {
    public static GameManager Instance;

    [Header("UI Screens")]
    public GameObject startScreen;
    public GameObject endScreen;
    public Text scoreText;

    private int score = 0;

    private void Awake() {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        Time.timeScale = 0f;  // Pause at start
    }

    public void StartGame() {
        startScreen.SetActive(false);
        Time.timeScale = 1f;
        score = 0;
    }

    public void AddScore(int amount) {
        score += amount;
    }

    public void EndGame() {
        Time.timeScale = 0f;
        endScreen.SetActive(true);
        scoreText.text = "Final Score: " + score.ToString();
    }

    public void RestartGame() {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame() {
        Application.Quit();
    }
}
