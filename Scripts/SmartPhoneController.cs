using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.GraphicsBuffer;
using static UnityEngine.Rendering.DebugUI;

public class SmartPhoneController : MonoBehaviour
{
    [SerializeField] private PlayerInput _playerInput;
    [SerializeField] private float endPos = 138f, startPos = -401.5f;
    [SerializeField] private List<FriendsCart> _carts;
    [SerializeField] private float _stepX;
    [SerializeField] private GameCotroller _gameCotroller;

    private FriendsCart _curFriend;
    private int _curCart = 0;
    private bool _IsTelOpen = false;
    private RectTransform rectTransform;


    private void Start()
    {
        _curFriend = _carts[0];
        rectTransform = GetComponent<RectTransform>();
        InputAction _interactAction = _playerInput.actions["OpenSmartPhone"];
        _interactAction.performed += TogglePhone;

        _interactAction = _playerInput.actions["SwitchFriends"];
        _interactAction.performed += SwitchFriend;
        //SelectFriend

        _interactAction = _playerInput.actions["SelectFriend"];
        _interactAction.performed += SelectFriends;
    }
    private void SelectFriends(InputAction.CallbackContext ctx)
    {
        if (_curFriend.CanUse == false)
            return;
        (float depress, float health, float stamina, Friends friend) FriendStat = _curFriend.GetFriendStats();
        _gameCotroller.SelectFriends(FriendStat.depress, FriendStat.health, FriendStat.stamina, FriendStat.friend);
        _curFriend.CanUse = false;
        _curFriend.Updatetatus();
    }
    private void SwitchFriend(InputAction.CallbackContext ctx)
    {
        float value = ctx.ReadValue<float>();
        int lastCart = _curCart;
        _curCart += (int)value;
        if (_curCart < 0)
            _curCart = 2;
        _curCart = _curCart % 3;
        _curFriend = _carts[_curCart];

        for (int i = 0; i < _carts.Count; i++)
        {
            RectTransform cartRT = _carts[i].GetComponent<RectTransform>();
            cartRT.DOComplete();
            float endPos = cartRT.anchoredPosition.x + (_stepX * value);

            if (endPos >= _stepX * (_carts.Count - 1))
                cartRT.anchoredPosition = new Vector2(cartRT.anchoredPosition.x - _stepX * (_carts.Count - 1), cartRT.anchoredPosition.y);
            else if (endPos <= -_stepX * (_carts.Count - 1))
                cartRT.anchoredPosition = new Vector2(cartRT.anchoredPosition.x + _stepX * (_carts.Count - 1), cartRT.anchoredPosition.y);
            else
                cartRT.DOAnchorPosX(endPos, 0.5f);
            
           //Debug.Log($"{_carts[i].gameObject.name} {endPos} {cartRT.anchoredPosition}");

        }

    }
    private void TogglePhone(InputAction.CallbackContext context)
    {
        if (!_IsTelOpen)
            rectTransform.DOAnchorPosY(endPos, 1f);
        else
            rectTransform.DOAnchorPosY(startPos, 1f);
        _IsTelOpen = !_IsTelOpen;
    }
}
