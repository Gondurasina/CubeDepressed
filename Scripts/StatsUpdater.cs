using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class StatsUpdater : MonoBehaviour
{
    [ComponentFieldSelector(typeof(ReactiveProperty<float>))]
    [SerializeField] private FieldRef<ReactiveProperty<float>> _propertyRef;
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private string _endSymbol = "";
    [SerializeField] private Image _bg;
    [SerializeField] private BGAnimtionBar _bGAnimtionBar;

    private ReactiveProperty<float> _targetProperty;
    private void Awake()
    {
        _targetProperty = _propertyRef.GetValue();
        _targetProperty.OnValueChanged += UpdateText;
        UpdateText(_targetProperty.Value);
    }
    private void UpdateText(float newValue)
    {

        if(_bg != null)
        {
            _text.text = newValue.ToString();
            _bGAnimtionBar?.StartAnimation(newValue / 100f, _bg);
        }

    }
}
