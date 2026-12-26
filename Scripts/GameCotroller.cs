using DG.Tweening;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class GameCotroller : OnDayEndClass
{
    private IWork _lastAction = null;
    private Dictionary<IWork, int> _history = new Dictionary<IWork, int>();

    public static float _baseBustStamina = 7f, _baseBustHealth = 7f, _baseBustDepress = 7f;
    [SerializeField] private float _baseFine = 3f, _basePower = 0.3f;
    [SerializeField] private List<TaskWindow> _tasks = new List<TaskWindow>();
    [SerializeField] private List<SuppliesStats> _food = new List<SuppliesStats>();
    [SerializeField] private SunController _sunCotroller;
    [SerializeField] private SleepAnimation _skipAnimation;


    public ReactiveProperty<float> _health = new ReactiveProperty<float>(100f, 100f, 0f),
    _money = new ReactiveProperty<float>(1000f, float.MaxValue, 0f),
    _stamina = new ReactiveProperty<float>(100f, 100f, 0f),
    _depressed = new ReactiveProperty<float>(100f, 100f, 0f);

    public static bool CanCubeMove { private set; get; } = true;
    public override void OnDayEnd()
    {
        _stamina.Value = 100f;
        foreach (SuppliesStats food in _food)
        {
            float price = food.GetPrice();
            int count = food.GetCount(), maxCount = food.GetMaxCount();
            float buySupplies = (maxCount - count) * price;
            if (buySupplies < _money.Value)
            {
                _money.Value -= buySupplies;
                food.BuyFood();
            }
        }
    }
    public void BustMoneyWorkPercent(float percent, WorkBehavior workBehavior)
    {
        foreach (TaskWindow task in _tasks)
        {
            if (task.GetWork().myBehavior != workBehavior)
                task.BustMoneyPercent(percent);
        }
    }
    public void BustMoneyWork(float money)
    {
        _money.Value += money;
    }
    public void StaminaUp(float stamina)
    {
        _stamina.Value += stamina;
    }
    public async void SelectFriends(float depress, float health, float stamina, Friends friend)
    {

        if (_sunCotroller.IsFriendsSleep(friend.WakeUpTime, friend.GoSleepTime))
        {
            Debug.Log(stamina);
            CanCubeMove = false;
            _depressed.Value += depress;
            _health.Value += health;
            _stamina.Value += stamina;
            await _skipAnimation.SkipTime(friend._duration);
            CanCubeMove = true;
        }
        //Debug.Log(!_sunCotroller.IsFriendsSleep(friend.WakeUpTime, friend.GoSleepTime));
    }
    public async void ToDoSomeThing(IWork work, Work Work)
    {
        if(_lastAction == null)
            _lastAction = work;
        if(_lastAction != work)
        {
            _lastAction.ResetStats();
            _history[_lastAction] = 0;
        }

        if (_history.ContainsKey(work))
        {


            _history[work] += 1;
            int curCount = _history[work];
            float newStamina = (Work._stamina > 0 ? 1 : 0) * (Work._stamina + Mathf.Pow(Work._stamina, 1 + _baseFine * curCount));
            float newDepress = (Work._depress > 0 ? 1 : 0) * (Work._depress + Mathf.Pow(Work._depress, 1 + _baseFine * curCount));
            Debug.Log($"stamina = {newStamina},depress = {newDepress}");
            work.UpdateStats(MathF.Round(newStamina, 1), MathF.Round(newDepress, 1));
            _depressed.Value -= newStamina;
            _stamina.Value -= newDepress;

        }
        else
        {
            _depressed.Value -= Work._depress;
            _stamina.Value -= Work._stamina;

            _history[work] = 1;
            
            int curCount = _history[work];
            float newStamina = (Work._stamina > 0 ? 1 : 0) * (Work._stamina + Mathf.Pow(Work._stamina, 1 + _baseFine * curCount));
            float newDepress = (Work._depress > 0 ? 1 : 0) * (Work._depress + Mathf.Pow(Work._depress, 1 + _baseFine * curCount));
            Debug.Log($"stamina = {newStamina},depress = {newDepress}");
            work.UpdateStats(MathF.Round(newStamina, 1), MathF.Round(newDepress, 1));
        }
        CanCubeMove = false;
        await _skipAnimation.SkipTime(Work._duration);
        CanCubeMove = true;
    }

    public override void UpdateStats(float stamina, float health)
    {
        
    }
}
