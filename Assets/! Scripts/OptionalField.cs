using System;
using UnityEngine;

[Serializable]
public class OptionalField<T>
{
    [field: SerializeField]
    public bool Enabled { get; set; } = false;
    [field: SerializeField]
    public T Value { get; set; }

    public OptionalField(T value)
    {
        Enabled = false;
        Value = value;
    }
}
