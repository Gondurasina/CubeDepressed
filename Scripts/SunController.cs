using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

public class SunController : MonoBehaviour
{
    public bool start = true;

    [SerializeField] private Transform PsevdoSun;
    [SerializeField] private float minetsInDay = 10;
    [SerializeField] private TextMeshProUGUI _time;
    [SerializeField] private Color _morningColor, _evningColor;
    [SerializeReference] private List<OnDayEndClass> OnDayEndActions;

    private float dayStart = 8f;

    public event Action OnDayEndAction;
    private void Start()
    {
        for (int i = 0; i < OnDayEndActions.Count; i++)
        {
            OnDayEndAction += OnDayEndActions[i].OnDayEnd;
        }
    }

    private void Update()
    {
        if(start)
            RotateSun();
    }
    public void TimeUnSkip()
    {
        start = true;
    }
    public void TimeSkip(float duration)
    {
        start = false;
        
        dayStart += duration;
        RotateSun();
    }
    public void CubeSleep()
    {
        start = false;
        _time.text = "8:00";
        dayStart = 8f;
        OnDayEndAction?.Invoke();
    }
    public void CubeWakeUp()
    {
        start = true;
    }
    private void RotateSun()
    {
        float hoursPerSecond = 24f / (minetsInDay * 60f);

        dayStart += hoursPerSecond * Time.deltaTime;
        dayStart %= 24f;
        if(dayStart == 0)
        {
            OnDayEndAction?.Invoke();
        }
        _time.text = $"{((int)dayStart)}:{Math.Truncate( 60f * (dayStart % 1f))}";
        float targetAngle = (dayStart / 24f) * 360f - 90f;
        PsevdoSun.rotation = Quaternion.Euler(targetAngle, 0f, 0f);
    }
    public bool IsFriendsSleep(float wakeUp, float wakeDOwn)
    {
        string[] timeSPlit = _time.text.Split(':');
        float hours = float.Parse(timeSPlit[0]), minets = float.Parse(timeSPlit[1]);
        minets = minets / 60f;
        float resultTime = hours + minets;
        return wakeUp < resultTime && wakeDOwn > resultTime;
    }
}
