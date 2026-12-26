using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FriendsCart :  OnDayEndClass
{
    [SerializeField] private TextMeshProUGUI _friendName, _friendDescription, _friendBustStamina, _friendBustHealth, _friendBustDepressed;
    [SerializeField] private Image _friendImage;

    public bool CanUse = true;
    public Friends _myFriend;

    private void Start()
    {
        OnDayEnd();
    }
    public override void OnDayEnd()
    {
        CanUse = true;
        Updatetatus();
        _friendName.text = _myFriend._name;
        _friendImage.sprite = _myFriend.Image;
        DayFriendsMood dayFriendsMood = _myFriend.GenerateMood();
        float _stamina = GameCotroller._baseBustStamina + dayFriendsMood.stamina * dayFriendsMood.difference,
            _health = GameCotroller._baseBustHealth + dayFriendsMood.health * dayFriendsMood.difference,
            _depress = GameCotroller._baseBustDepress + dayFriendsMood.depressed * dayFriendsMood.difference;


        _friendBustStamina.text = (_stamina).ToString(_stamina % 1f == 0 ? "F0" : "F2");
        _friendBustHealth.text = (_health).ToString(_health % 1f == 0 ? "F0" : "F2");
        _friendBustDepressed.text = (_depress).ToString(_health % 1f == 0 ? "F0" : "F2");
    }
    public (float depress, float health, float stamina, Friends friend) GetFriendStats()
    {
        return (float.Parse(_friendBustDepressed.text), float.Parse(_friendBustHealth.text), float.Parse(_friendBustStamina.text), _myFriend);
    }

    public override void UpdateStats(float stamina, float depress)
    {
        
    }
    public void Updatetatus()
    {
        _friendDescription.text = CanUse ? "can go for a walk" : "tired";
    }
}