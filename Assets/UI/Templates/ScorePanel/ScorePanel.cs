using UnityEngine.UIElements;

public class ScorePanel
{
    public TemplateContainer Template { get; }

    private Label scoreLabel;
    private Label highScoreLabel;

    public ScorePanel(TemplateContainer template)
    {
        Template = template;
        Initialize();
    }

    private void Initialize()
    {
        scoreLabel = Template.Q<Label>("ScoreLabel");
        highScoreLabel = Template.Q<Label>("HighScoreLabel");

        GameManager.Instance.ScoreChanged += UpdateScoreText;
        PlayerData.HighScoreChanged += UpdateHighScoreText;

        UpdateScoreText(GameManager.Instance.Score);
        UpdateHighScoreText(PlayerData.HighScore);
    }

    public void Cleanup()
    {
        GameManager.Instance.ScoreChanged -= UpdateScoreText;
        PlayerData.HighScoreChanged -= UpdateHighScoreText;
    }

    private void UpdateScoreText(int score)
    {
        scoreLabel.text = $"Score: {score}";
    }

    private void UpdateHighScoreText(int highScore)
    {
        highScoreLabel.text = $"High Score: {highScore}";
    }
}
