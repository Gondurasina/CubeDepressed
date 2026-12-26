using UnityEngine;

public class FocusAction : MonoBehaviour, IAction
{
    [SerializeField] private Vector2 _targetVector;
    [SerializeField] private GameObject _targetGameobject;
    [SerializeField] private CameraWatch _cameraWatch;
    public void ToDoSomething()
    {
        _cameraWatch.FocusCameraOnObject(_targetGameobject, _targetVector, ClueText.IsActive);
    }
}
