using DG.Tweening;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class GameCotroller : MonoBehaviour
{
    private IWork _lastAction = null;
    private Dictionary<IWork, int> _history = new Dictionary<IWork, int>();

    public static float _baseBustStamina = 7f, _baseBustHealth = 7f, _baseBustDepress = 7f;
    [SerializeField] private float _baseFine = 3f, _basePower = 0.3f;
    [SerializeField] private List<TaskWindow> _tasks = new List<TaskWindow>();
    [SerializeField] private List<SuppliesStats> _food = new List<SuppliesStats>();
    [SerializeField] private SunController _sunCotroller;
    [SerializeField] private SleepAnimation _skipAnimation;
    [SerializeField] private GameOver _gameOver;
    [SerializeField] private CameraWatch _cameraWatch;
    [SerializeField] private Transform _cube;


    public ReactiveProperty<float> _health = new ReactiveProperty<float>(100f, 100f, 0f),
    _money = new ReactiveProperty<float>(1000f, float.MaxValue, 0f),
    _stamina = new ReactiveProperty<float>(100f, 100f, 0f),
    _depressed = new ReactiveProperty<float>(50f, 100f, 0f);

    public static bool CanCubeMove { private set; get; } = true;
    //public override void OnDayEnd()
    //{
    //    _health.Value = 100f;
    //    _stamina.Value = _stamina.Value / 2f;
    //    foreach (SuppliesStats food in _food)
    //    {
    //        float price = food.GetPrice();
    //        int count = food.GetCount(), maxCount = food.GetMaxCount();
    //        float buySupplies = (maxCount - count) * price;
    //        if (buySupplies < _money.Value)
    //        {
    //            _money.Value -= buySupplies;
    //            food.BuyFood();
    //        }
    //    }
    //}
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
            _depressed.Value -= depress;
            _health.Value += health;
            _stamina.Value += stamina;
            await _skipAnimation.SkipTime(friend._duration);
            Debug.Log($"{_depressed.Value} {_health.Value} {_stamina.Value}");
            Debug.Log($"{_depressed.Value == 100f} {_health.Value == 0f} {_stamina.Value == 0f}");
            if (_depressed.Value == 100f || _health.Value == 0f || _stamina.Value == 0f)
            {
                Dead();
            }
            else
                CanCubeMove = true;
        }

        //Debug.Log(!_sunCotroller.IsFriendsSleep(friend.WakeUpTime, friend.GoSleepTime));
    }
    private void Dead()
    {
        CanCubeMove = false;
        _gameOver.SetText(_depressed.Value, _stamina.Value, _health.Value);
        _cameraWatch.UnFocus();
        _cube.position = new Vector3(23.6700001f, 6.52699995f, 10.2790003f);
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
            _depressed.Value += newStamina;
            _stamina.Value -= newDepress;

        }
        else
        {
            _depressed.Value += Work._depress;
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
        if (_depressed.Value == 100f || _health.Value == 0f || _stamina.Value == 0f)
        {
            Dead();
        }
        else
            CanCubeMove = true;
    }
    public void RestartGame()
    {
        _gameOver.Clear();
        _health.Value = 100f;
        _money.Value = 1000f;
        _stamina.Value = 100f;
        _depressed.Value = 50f;
        CanCubeMove = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
