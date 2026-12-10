using System;
using UnityEngine;

[Serializable]
public class Stat
{
    [SerializeField] private float baseValue;
    [SerializeField] private float maximumValue;

    public float BaseValue => baseValue;
    public float MaximumValue => maximumValue;

    internal Stat(float _baseValue, float _maximumValue)
    {
        baseValue = _baseValue;
        maximumValue = _maximumValue;
    }

    internal void SetBase(float value)
    {
        baseValue = value;
    }

    internal void SetMaximum(float value)
    {
        maximumValue = value;
    }

}