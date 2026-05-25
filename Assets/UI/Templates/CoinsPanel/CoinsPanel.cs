using UnityEngine.UIElements;

public class CoinsPanel
{
    public TemplateContainer Template { get; }

    private Label coinsLabel;

    public CoinsPanel(TemplateContainer template)
    {
        Template = template;
        Initialize();
    }

    private void Initialize()
    {
        coinsLabel = Template.Q<Label>("CoinsLabel");

        PlayerData.CoinsChanged += UpdateCoinsText;

        UpdateCoinsText(PlayerData.Coins);
    }

    public void Cleanup()
    {
        PlayerData.CoinsChanged -= UpdateCoinsText;
    }

    private void UpdateCoinsText(int coins)
    {
        coinsLabel.text = coins.ToString();
    }
}
