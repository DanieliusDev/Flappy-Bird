using Unity.VisualScripting;
using UnityEngine;

public class CharacterSelect : MonoBehaviour
{
    [field: SerializeField]
    public CharacterDatabase CharacterDatabase { get; private set; }

    private SpriteRenderer sr;
    private Animator animator;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        UpdateCharacter();
    }

    private void UpdateCharacter()
    {
        Character character = CharacterDatabase.GetCharacter(PlayerData.SelectedCharacter);
        sr.sprite = character.Sprite;
        animator.runtimeAnimatorController = character.Animation;
    }
}
