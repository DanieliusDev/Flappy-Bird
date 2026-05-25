using System;
using UnityEngine;

[Serializable]
public class Character
{
    [field: SerializeField]
    public Sprite Sprite { get; set; }
    [field: SerializeField]
    public RuntimeAnimatorController Animation { get; set; }
    [field: SerializeField]
    public int Price { get; set; }
}
    