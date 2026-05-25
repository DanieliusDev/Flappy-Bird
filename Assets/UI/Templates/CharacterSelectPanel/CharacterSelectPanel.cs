using UnityEngine.UIElements;

public class CharacterSelectPanel
{
    public TemplateContainer Template { get; private set; }

    private readonly CharacterDatabase characterDatabase;
    private Button previousCharacterButton;
    private Button nextCharacterButton;
    private Button chartacterSelectButton;
    private VisualElement selectedCharacterImage;
    private int currentCharacterIndex;

    public CharacterSelectPanel(TemplateContainer template, CharacterDatabase characterDatabase)
    {
        Template = template;
        this.characterDatabase = characterDatabase;
        Initialize();
    }

    private void Initialize()
    {
        previousCharacterButton = Template.Q<Button>("PreviousCharacterButton");
        nextCharacterButton = Template.Q<Button>("NextCharacterButton");
        chartacterSelectButton = Template.Q<Button>("CharacterSelectButton");
        selectedCharacterImage = Template.Q<VisualElement>("SelectedCharacterImage");

        currentCharacterIndex = PlayerData.SelectedCharacter;

        previousCharacterButton.clicked += PreviousCharacter;
        nextCharacterButton.clicked += NextCharacter;

        UpdateUI();
    }

    public void Cleanup()
    {
        previousCharacterButton.clicked -= PreviousCharacter;
        nextCharacterButton.clicked -= NextCharacter;
        chartacterSelectButton.clicked -= SelectCharacter;
        chartacterSelectButton.clicked -= BuyCharacter;
    }

    private void PreviousCharacter()
    {
        // go to the previous character but wrap around to the last character if at the beginning
        currentCharacterIndex = (currentCharacterIndex - 1 + characterDatabase.Count) % characterDatabase.Count;
        UpdateUI();
    }

    private void NextCharacter()
    {
        // go to the next character but wrap around to the first character if at the end
        currentCharacterIndex = (currentCharacterIndex + 1) % characterDatabase.Count;
        UpdateUI();
    }

    private void SelectCharacter()
    {
        PlayerData.SelectedCharacter = currentCharacterIndex;
        UpdateUI();
    }

    private void BuyCharacter()
    {
        Character playerSkin = characterDatabase.GetCharacter(currentCharacterIndex);
        if (PlayerData.Coins >= playerSkin.Price)
        {
            PlayerData.Coins -= playerSkin.Price;
            PlayerData.UnlockedCharacters.Add(currentCharacterIndex);
            SelectCharacter();
        }
        UpdateUI();
    }

    private void UpdateUI()
    {
        Character playerSkin = characterDatabase.GetCharacter(currentCharacterIndex);

        selectedCharacterImage.style.backgroundImage = new StyleBackground(playerSkin.Sprite);

        if (currentCharacterIndex == PlayerData.SelectedCharacter)
        {
            chartacterSelectButton.SetEnabled(false);
            chartacterSelectButton.text = "Selected";
        }
        else if (PlayerData.UnlockedCharacters.Contains(currentCharacterIndex))
        {
            chartacterSelectButton.SetEnabled(true);
            chartacterSelectButton.text = "Select";
            chartacterSelectButton.clicked -= BuyCharacter;
            chartacterSelectButton.clicked += SelectCharacter;
        }
        else
        {
            chartacterSelectButton.SetEnabled(PlayerData.Coins >= playerSkin.Price);
            chartacterSelectButton.text = $"Buy - {playerSkin.Price}";
            chartacterSelectButton.clicked -= SelectCharacter;
            chartacterSelectButton.clicked += BuyCharacter;
        }
    }
}
