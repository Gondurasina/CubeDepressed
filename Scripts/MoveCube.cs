using DG.Tweening;
using System.Threading.Tasks;
using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

public class MoveCube : MonoBehaviour
{
    private CharacterController _controller;
    private Vector2 _moveInput, _lookInput;
    private Vector3 _velocity;
    private float _xRotation = 0f;

    [SerializeField] private Clue _clue;
    [SerializeField] private Vector3 _cameraOffset;
    [SerializeField] private float speed = 5.0f, _gravity = -9.81f, _mouseSensitivity = 100f, _jumpHeight = 1f;
    [SerializeField] private Transform _playerBody, _camera;
    private void Start()
    {
        _controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    public void OnMove(InputValue value)
    {
        _moveInput = value.Get<Vector2>();
    }
    public void OnJump(InputValue value)
    {
        if (_clue.ClueText != null && ClueText.IsActive)
            return;
        if (IsGrounded())
        {
            if (_velocity.y < 0)
            {
                _velocity.y = -2f;
            }
            _velocity.y = Mathf.Sqrt(_jumpHeight * -2f * _gravity);
        }
    }
    private void Update()
    {
        if (_clue.ClueText != null && ClueText.IsActive)
            return;
        if(!GameCotroller.CanCubeMove)
            return;
        Vector3 move = transform.right * _moveInput.x + transform.forward * _moveInput.y;
        _velocity.y += _gravity * Time.deltaTime;
        _controller.Move(_velocity * Time.deltaTime);
        _controller.Move(move * speed * Time.deltaTime);
        
        RotateMainCamera();
    }
    public void OnLook(InputValue value)
    {
        _lookInput = value.Get<Vector2>();
    }
    private void RotateMainCamera()
    {
        float mouseX = _lookInput.x * _mouseSensitivity;
        float mouseY = _lookInput.y * _mouseSensitivity;

        _xRotation -= mouseY;
        _xRotation = Mathf.Clamp(_xRotation, -90f, 90f);
        _camera.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);

        if (_playerBody != null)
        {
            _playerBody.Rotate(Vector3.up * mouseX);
        }
    }
    private bool IsGrounded()
    {
        return Physics.Raycast(
            transform.position,
            Vector3.down,
            _controller.height / 2
        );
    }
}