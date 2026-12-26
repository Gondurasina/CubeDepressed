using DG.Tweening;
using UnityEngine;

public class BridgeAction : MonoBehaviour, IAction
{
    [SerializeField] private FoodChecker _foodChecker;
    [SerializeField] private Transform _door;
    [SerializeField] private float _startRotateZ, _endRotateZ;
    [SerializeField] private Vector2 _targetVector;
    [SerializeField] private GameObject _targetGameobject;
    [SerializeField] private CameraWatch _cameraWatch;
    public void ToDoSomething()
    {
        _foodChecker.enabled = ClueText.IsActive;
        _cameraWatch.FocusCameraOnObject(_targetGameobject, _targetVector, ClueText.IsActive);
        _door.DOComplete();
        _door.DOLocalRotate(new Vector3(_door.localRotation.x, _door.localRotation.y, CameraWatch.CameraFocus ? _endRotateZ  : _startRotateZ), 1f);
        
    }
}
