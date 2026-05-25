using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenu : UIBehaviour
{
    [field: SerializeField]
    public CharacterDatabase CharacterDatabase { get; set; }

    private CoinsPanel coinsPanel;
    private CharacterSelectPanel characterSelectPanel;
    private Button playButton;
    private Button quitButton;
    private PlayerInput input;

    private int Coins
    {
        get => PlayerPrefs.GetInt("Coins", 0);
        set => PlayerPrefs.SetInt("Coins", value);
    }

    protected override void Awake()
    {
        base.Awake();

        coinsPanel = new(Root.Q<TemplateContainer>("CoinsPanel"));
        characterSelectPanel = new(Root.Q<TemplateContainer>("CharacterSelectPanel"), CharacterDatabase);
        playButton = Root.Q<Button>("PlayButton");
        quitButton = Root.Q<Button>("QuitButton");
        input = GetComponent<PlayerInput>();

        playButton.clicked += Play;
        quitButton.clicked += Quit;
        input.actions["Play"].performed += OnPlayAction;
        input.actions["Quit"].performed += OnQuitAction;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        coinsPanel.Cleanup();
        characterSelectPanel.Cleanup();
        playButton.clicked -= Play;
        quitButton.clicked -= Quit;
        input.actions["Play"].performed -= OnPlayAction;
        input.actions["Quit"].performed -= OnQuitAction;
    }

    private void Play()
    {
        static void LoadScene() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        AudioManager.WaitAndRun(AudioManager.Instance.ButtonClickSFX, LoadScene);
    }

    private void Quit()
    {
        static void Quit() => Application.Quit();
        AudioManager.WaitAndRun(AudioManager.Instance.ButtonClickSFX, Quit);
    }

    private void OnPlayAction(InputAction.CallbackContext _)
    {
        AudioManager.Instance.ButtonClickSFX.Play();
        Play();
    }

    private void OnQuitAction(InputAction.CallbackContext _)
    {
        AudioManager.Instance.ButtonClickSFX.Play();
        Quit();
    }
}
