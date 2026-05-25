using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class UIBehaviour : MonoBehaviour
{
    protected UIDocument Document { get; private set; }
    protected VisualElement Root { get; private set; }

    private List<Button> buttons;

    protected virtual void Awake()
    {
        Document = GetComponent<UIDocument>();
        Root = Document.rootVisualElement;

        buttons = Root.Query<Button>().ToList();

        foreach (var button in buttons) button.clicked += OnButtonClick;
    }

    protected virtual void OnDestroy()
    {
        foreach (var button in buttons) button.clicked -= OnButtonClick;
    }

    private void OnButtonClick()
    {
        AudioManager.Instance.ButtonClickSFX.Play();
    }
}
