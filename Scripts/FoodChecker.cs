using UnityEngine;
using UnityEngine.InputSystem;

public class FoodChecker : MonoBehaviour
{
    [SerializeField] private GameCotroller _gameController;
    [SerializeField] private InputActionReference _interactAction;
    [SerializeField] private LayerMask hoverableLayers = ~0;
    [SerializeField] private float maxDistance = 100f;
    
    private SuppliesHover _curSupplies;
    private Camera targetCamera;

    private void Awake()
    {
        targetCamera = GetComponent<Camera>();
        _interactAction.action.performed += OnInteract;
        _interactAction.action.Enable();
    }
    private void OnInteract(InputAction.CallbackContext context)
    {

        if (_curSupplies != null)
        {
            if (!CameraWatch.CameraFocus)
            {
                _curSupplies.enabled = false;
                _curSupplies = null;
                return;
            }
            (int stamina, int count) stats = _curSupplies.GetSuppliesStats();
            if(stats.count > 0)
            {
                _gameController.StaminaUp(stats.stamina);
                _curSupplies.GetStats().Eat();
            }
        }
    }

    private void Update()
    {
        if (!CameraWatch.CameraFocus)
            return;
            
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = targetCamera.ScreenPointToRay(mousePos);

        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, hoverableLayers))
        {

            if(hit.transform.TryGetComponent<SuppliesHover>(out SuppliesHover supplies))
            {
                if (_curSupplies!= null && _curSupplies != supplies)
                    _curSupplies.enabled = false;
                _curSupplies = supplies;
                _curSupplies.enabled = true;
            }
        }
        else
        {
            if(_curSupplies != null)
            {
                _curSupplies.enabled = false;
                _curSupplies = null;
            }

        }
    }

}
