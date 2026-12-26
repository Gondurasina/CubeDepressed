using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class BGAnimtionBar : MonoBehaviour
{
    [SerializeField] private Image _whiteBgImage;
    [SerializeField] private float _duration;

    public async Task StartAnimation(float targetValue, Image bg)
    {
        if(_whiteBgImage.fillAmount > targetValue)
        {
            bg.fillAmount = targetValue;
            float S = _whiteBgImage.fillAmount - targetValue;
            while(_whiteBgImage.fillAmount > targetValue)
            {
                float U = S / _duration * Time.deltaTime;
                _whiteBgImage.fillAmount -= U;
                await Task.Yield();
            }
        }
        else
        {
            _whiteBgImage.fillAmount = targetValue;
            float S = bg.fillAmount - targetValue;
            while (bg.fillAmount < targetValue)
            {
                float U = S / _duration * Time.deltaTime;
                bg.fillAmount -= U;
                await Task.Yield();
            }
        }
    }
}
