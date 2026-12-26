using System;
using UnityEngine;

public abstract class OnDayEndClass : MonoBehaviour
{
    public abstract void UpdateStats(float stamina, float depress);
    public abstract void OnDayEnd();
}