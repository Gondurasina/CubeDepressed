using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class SleepAnimation : MonoBehaviour
{
    [SerializeField] private Button _sleepButton;
    [SerializeField] private Image _bg;
    [SerializeField] private float _timeToOne;
    [SerializeField] private SunController _sunCotroller;

    private void Start()
    {
        _sleepButton.onClick.AddListener(() => StartAniation());
    }
    public void StartAniation()
    {
        Animation();
    }
    private async Task Animation()
    {
        Debug.Log("регает");
        float _curTime = 0f;
        float alphaStep = 1f / _timeToOne;
        while (_curTime < _timeToOne)
        {
            _curTime += Time.deltaTime;
            float curAlpha = _bg.color.a + alphaStep * Time.deltaTime;
            _bg.color = new Color(_bg.color.r, _bg.color.g, _bg.color.b, curAlpha);

            await Task.Yield();
        }

        _sunCotroller.CubeSleep();
        while (_curTime > 0)
        {
            _curTime -= Time.deltaTime;
            float curAlpha = _bg.color.a - alphaStep * Time.deltaTime;
            _bg.color = new Color(_bg.color.r, _bg.color.g, _bg.color.b, curAlpha);

            await Task.Yield();
        }
        _sunCotroller.CubeWakeUp();
    }
    public async Task SkipTime(float duration)
    {
        Debug.Log("регает");
        float _curTime = 0f;
        float alphaStep = 1f / _timeToOne;
        while (_curTime < _timeToOne)
        {
            _curTime += Time.deltaTime;
            float curAlpha = _bg.color.a + alphaStep * Time.deltaTime;
            _bg.color = new Color(_bg.color.r, _bg.color.g, _bg.color.b, curAlpha);

            await Task.Yield();
        }

        _sunCotroller.TimeSkip(duration);
        while (_curTime > 0)
        {
            _curTime -= Time.deltaTime;
            float curAlpha = _bg.color.a - alphaStep * Time.deltaTime;
            _bg.color = new Color(_bg.color.r, _bg.color.g, _bg.color.b, curAlpha);

            await Task.Yield();
        }
        _sunCotroller.TimeUnSkip();
    }

}
