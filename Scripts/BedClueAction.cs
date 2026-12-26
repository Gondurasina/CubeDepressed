using UnityEngine;
using UnityEngine.UI;

public class BedClueAction : MonoBehaviour, IAction
{
    [SerializeField] private GameObject _targetGameobject;
    [SerializeField] private GameObject _sleep;
    [SerializeField] private CameraWatch _cameraWatch;
    [SerializeField] private Vector2 _targetVector;

    public void ToDoSomething()
    {
        _sleep.SetActive(!_sleep.activeSelf);
        _cameraWatch?.FocusCameraOnObject(gameObject, _targetVector, ClueText.IsActive);
    }
}
