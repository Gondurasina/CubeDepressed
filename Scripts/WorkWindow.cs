using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TaskWindow : OnDayEndClass, IWork
{
    [SerializeField] private Button _myButton;
    [SerializeField] private GameCotroller _gameController;
    [SerializeField] private TextMeshProUGUI _moneyValue, _depressValue, _staminaValue, _nameText, _descriptionText;
    [SerializeField] private Work _myWork;

    public override void OnDayEnd()
    {
        _moneyValue.text = _myWork._money.ToString();
        _depressValue.text = _myWork._depress.ToString();
        _staminaValue.text = _myWork._stamina.ToString();
        _nameText.text = _myWork._name;
    }

    internal void BustMoneyPercent(float percent)
    {

    }

    private void Start()
    {
        _myButton.onClick.AddListener(() => _gameController.ToDoSomeThing(this, _myWork));
        OnDayEnd();
    }
    public Work GetWork() { return _myWork; }

    public override void UpdateStats(float stamina, float depress)
    {
        _depressValue.text = depress.ToString();
        _staminaValue.text = stamina.ToString();
    }

    public void ResetStats()
    {
        _depressValue.text = _myWork._depress.ToString();
        _staminaValue.text = _myWork._stamina.ToString();
    }
}
