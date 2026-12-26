using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "Work", menuName = "Scriptable Objects/Work")]
public class Work : ActionTask
{
    public float _money, _colvoForFine;
    public WorkBehavior myBehavior;
}
        