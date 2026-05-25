using UnityEngine.UIElements;

public class Game : UIBehaviour
{
    private ScorePanel scorePanel;
    private CoinsPanel coinsPanel;
    private GameOverPanel gameOverPanel;
    private VisualElement startPanel;

    private void Start()
    {
        scorePanel = new(Root.Q<TemplateContainer>("ScorePanel"));
        coinsPanel = new(Root.Q<TemplateContainer>("CoinsPanel"));
        gameOverPanel = new(Root.Q<TemplateContainer>("GameOverPanel"));
        startPanel = Root.Q<VisualElement>("StartPanel");

        GameManager.Instance.GameResumed += OnGameResumed;
        GameManager.Instance.GameEnded += OnGameEnded;

        gameOverPanel.Template.style.display = DisplayStyle.None; // Initially disable lose panel
        startPanel.style.display = DisplayStyle.Flex; // Show start panel
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        scorePanel.Cleanup();
        coinsPanel.Cleanup();
        gameOverPanel.Cleanup();

        GameManager.Instance.GameResumed -= OnGameResumed;
        GameManager.Instance.GameEnded -= OnGameEnded;
    }

    private void OnGameResumed() => startPanel.style.display = DisplayStyle.None;

    private void OnGameEnded() => gameOverPanel.Template.style.display = DisplayStyle.Flex;
}
