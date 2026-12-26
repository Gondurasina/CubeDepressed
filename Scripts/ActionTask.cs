using System.Collections.Generic;
using UnityEngine;

public abstract class ActionTask : ScriptableObject
{
    public float _duration;
    public float _stamina, _depress, _health;
    public string _name;
    public float PositiveChance;
    public List<string> PositiveList;
    public float NegativeChance;
    public List<string> NegativeList;
    public bool CheckNormalizedChance(float chance)
    {
        return Random.value * 100 < chance;
    }
}
