using System;
using UnityEngine;

public enum KeyType { GoldenKey }


public enum StatType { Strength }


[Serializable]
public class Stat
{
    
    public string statName;
    
    public StatType statType;
    
    [Range(1, 100)]
    public int statValue;
    
}
