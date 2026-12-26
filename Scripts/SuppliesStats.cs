using TMPro;
using UnityEngine;

public class SuppliesStats : MonoBehaviour
{
    [SerializeField] private int _count, _maxCount, _bustStamina;
    [SerializeField] float _price;
    [SerializeField] private TextMeshProUGUI _countText, _bustStaminaText;


    private void Start()
    {
        _count = _maxCount;
    }
    public void SetStats()
    {
        _countText.text = $"{_count} / {_maxCount}";
        _bustStaminaText.text = $"+ {_bustStamina}";
    }
    public void BuyFood()
    {
        _count = _maxCount;
        SetStats();
    }
    public float GetPrice()
    {
        return _price;
    }
    public int GetCount()
    {
        return _count;
    }
    public int GetMaxCount()
    {
        return _maxCount;
    }
    public int GetStamina()
    {
        return _bustStamina;
    }
    public void Eat()
    {
        Debug.Log($"съели {_count}");
        _count--;
        SetStats();


    }
}
