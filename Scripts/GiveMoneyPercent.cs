using System;
using UnityEngine;
[Serializable]
[CreateAssetMenu(fileName = "GiveMoney", menuName = "Scriptable Objects/GiveMoney")]
public class GiveMoneyPercent : WorkBehavior
{
    public override void OnWork(GameCotroller gameCotroller, float money)
    {
        gameCotroller.BustMoneyWorkPercent(money, this);
    }
}
