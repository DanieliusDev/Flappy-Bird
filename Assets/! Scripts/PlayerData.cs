using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerData
{
    private const string HighScoreKey = "HighScore";
    private const string CoinsKey = "Coins";
    private const string SelectedCharacterKey = "SelectedCharacter";
    private const string UnlockedCharactersKey = "UnlockedCharacters";

    public static event Action<int> HighScoreChanged;
    public static event Action<int> CoinsChanged;
    public static event Action<int> SelectedCharacterChanged;

    public static int HighScore
    {
        get => PlayerPrefs.GetInt(HighScoreKey, 0);
        set
        {
            PlayerPrefs.SetInt(HighScoreKey, value);
            HighScoreChanged?.Invoke(value);
        }
    }

    public static int Coins
    {
        get => PlayerPrefs.GetInt(CoinsKey, 0);
        set
        {
            PlayerPrefs.SetInt(CoinsKey, value);
            CoinsChanged?.Invoke(value);
        }
    }

    public static int SelectedCharacter
    {
        get => PlayerPrefs.GetInt(SelectedCharacterKey, 0);
        set
        {
            PlayerPrefs.SetInt(SelectedCharacterKey, value);
            SelectedCharacterChanged?.Invoke(value);
        }
    }

    public static readonly UnlockedCharacters UnlockedCharacters = new(UnlockedCharactersKey);
}

public class UnlockedCharacters
{
    private string unlockedCharactersKey;
    private HashSet<int> unlockedCharacters;

    public UnlockedCharacters(string key)
    {
        unlockedCharactersKey = key;
        Load();
    }

    private void Load()
    {
        string str = PlayerPrefs.GetString(unlockedCharactersKey, "0");
        unlockedCharacters = new HashSet<int>(str.Split(',').Select(int.Parse));
    }

    private void Save()
    {
        string str = string.Join(",", unlockedCharacters);
        PlayerPrefs.SetString(unlockedCharactersKey, str);
    }

    public bool Contains(int index) => unlockedCharacters.Contains(index);

    public void Add(int index)
    {
        if (unlockedCharacters.Add(index))
        {
            Save();
        }
    }

    public void Remove(int index)
    {
        if (unlockedCharacters.Remove(index))
        {
            Save();
        }
    }
}
