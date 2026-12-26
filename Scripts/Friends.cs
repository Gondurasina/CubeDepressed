using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "Friends", menuName = "Scriptable Objects/Friends")]
public class Friends : ActionTask
{
    public float WakeUpTime = 9f, GoSleepTime = 22f;
    public Sprite Image;
    public DayFriendsMood GenerateMood()
    {
        DayFriendsMood dayFriendsMood;
        bool negative = CheckNormalizedChance(NegativeChance), positive = CheckNormalizedChance(PositiveChance);
        //Debug.Log($"{negative} {positive}");
        if(negative == positive)
        {
            dayFriendsMood = new DayFriendsMood(0, 0, 0);
        }
        else if(negative)
        {
            dayFriendsMood = new DayFriendsMood(-_stamina, -_depress, -_health);
            dayFriendsMood.difference = PositiveChance / NegativeChance;
        }
        else
        {
            dayFriendsMood = new DayFriendsMood(_stamina, _depress, _health);
            dayFriendsMood.difference = NegativeChance  / PositiveChance;

        }
        return dayFriendsMood;  
    }
}
public class DayFriendsMood
{
    public float depressed, health, stamina, difference;
    public DayFriendsMood(float newStamina, float newDepressed, float newHealth)
    {
        depressed = newDepressed;
        health = newHealth;
        stamina = newStamina;
    }
}
