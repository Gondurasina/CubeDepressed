using UnityEngine;

public abstract class WorkBehavior : ScriptableObject
{
    public abstract void OnWork(GameCotroller gameCotroller, float value);
}
