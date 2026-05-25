using UnityEngine;

[CreateAssetMenu(fileName = "CharacterDatabase", menuName = "Scriptable Objects/Character Database")]
public class CharacterDatabase : ScriptableObject
{
    [SerializeField]
    private Character[] characters;

    public int Count => characters.Length;

    public Character GetCharacter(int index)
    {
        return characters[index];
    }
}
