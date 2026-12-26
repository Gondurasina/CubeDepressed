using UnityEngine;
using UnityEngine.InputSystem;

public class ClueText : MonoBehaviour
{
    [SerializeField] private string clueText;
    [SerializeField] private Sprite buttonSprite;
    [SerializeField] private InputActionReference _interactAction;
    [SerializeField] private MonoBehaviour _actionMonoBeh;
    
    private IAction _action => _actionMonoBeh as IAction;

    public static bool IsActive { get; private set; } = false;
    private void OnEnable()
    {
        if (_interactAction == null || _interactAction.action == null) return;

        _interactAction.action.performed += OnInteract;
        _interactAction.action.Enable();
    }

    private void OnDisable()
    {
        if (_interactAction == null || _interactAction.action != null)
        {
            _interactAction.action.performed -= OnInteract;
        }
    }
    private void OnInteract(InputAction.CallbackContext context)
    {
        IsActive = !IsActive;
        _action?.ToDoSomething();
        

    }
    public string GetText()
    {
        return clueText;
    }
    public Sprite GetSprite()
    {
        return buttonSprite;
    }
}
