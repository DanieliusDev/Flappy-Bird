using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class GameOverPanel
{
    public TemplateContainer Template { get; }

    private Button restartButton;
    private Button mainMenuButton;
    private PlayerInput input;

    public GameOverPanel(TemplateContainer template)
    {
        Template = template;
        Initialize();
    }

    private void Initialize()
    {
        restartButton = Template.Q<Button>("RestartButton");
        mainMenuButton = Template.Q<Button>("MainMenuButton");
        input = GameObject.FindWithTag("Player").GetComponent<PlayerInput>();

        restartButton.clicked += RestartGame;
        mainMenuButton.clicked += BackToMainMenu;
        input.actions["Restart"].performed += _ => RestartGame();
        input.actions["Main Menu"].performed += _ => BackToMainMenu();
    }

    public void Cleanup()
    {
        restartButton.clicked -= RestartGame;
        mainMenuButton.clicked -= BackToMainMenu;
        input.actions["Restart"].performed -= _ => RestartGame();
        input.actions["Main Menu"].performed -= _ => BackToMainMenu();
    }

    private void RestartGame()
    {
        if (!GameManager.Instance.IsGameOver) return;

        AudioManager.Instance.ButtonClickSFX.Play();
        GameManager.Instance.RestartGame();
    }

    private void BackToMainMenu()
    {
        if (!GameManager.Instance.IsGameOver) return;

        AudioManager.Instance.ButtonClickSFX.Play();
        GameManager.Instance.BackToMainMenu();
    }
}
