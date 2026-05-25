using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public event Action<int> ScoreChanged;
    public event Action GameResumed;
    public event Action GameEnded;

    [field: SerializeField]
    public float GameSpeed { get; set; } = 2f;
    [field: SerializeField]
    public float MaxGameSpeed { get; set; } = 5f;
    [field: SerializeField]
    public float GameSpeedIncrement { get; set; } = 0.1f;

    public bool IsGameOver { get; private set; } = false;
    public bool IsGamePaused { get; private set; } = true;
    public int Score { get; private set; }

    private void Awake()
    {
        Instance = this;
        
        Time.timeScale = 0f; // Initially pause the game
    }

    public void IncrementScore()
    {
        Score++;

        if (Score % 5 == 0) // check if the score is a multiple of 5
            GameSpeed = Mathf.Clamp(GameSpeed + GameSpeedIncrement, 0, MaxGameSpeed);

        PlayerData.Coins++;
        if (Score > PlayerData.HighScore) PlayerData.HighScore = Score;
        AudioManager.Instance.ScoreSFX.Play();
        ScoreChanged?.Invoke(Score);
    }

    public void PauseGame()
    {
        if (IsGamePaused) return;

        IsGamePaused = true;
        Time.timeScale = 0f; // Pause the game
    }

    public void ResumeGame()
    {
        if (!IsGamePaused) return;

        IsGamePaused = false;
        Time.timeScale = 1f; // Resume the game
        GameResumed?.Invoke();
    }

    public void EndGame()
    {
        if (IsGameOver) return;

        IsGameOver = true;
        Time.timeScale = 0f; // Pause the game

        AudioManager.Instance.GameOverSFX.Play();
        AudioManager.Instance.BackgroundMusic.pitch = 0.75f;

        GameEnded?.Invoke();
    }

    public void RestartGame()
    {
        if (!IsGameOver) return;

        static void LoadScene() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        AudioManager.WaitAndRun(AudioManager.Instance.ButtonClickSFX, LoadScene);
    }

    public void BackToMainMenu()
    {
        if (!IsGameOver) return;

        static void LoadScene() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
        AudioManager.WaitAndRun(AudioManager.Instance.ButtonClickSFX, LoadScene);
    }
}
