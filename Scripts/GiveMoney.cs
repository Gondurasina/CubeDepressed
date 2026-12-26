using System;
using UnityEngine;
[Serializable]
[CreateAssetMenu(fileName = "GiveMoneyPercent", menuName = "Scriptable Objects/GiveMoney")]
public class GiveMoney : WorkBehavior
{
    public override void OnWork(GameCotroller gameCotroller, float percent)
    {
        gameCotroller.BustMoneyWork(percent);
    }
}
