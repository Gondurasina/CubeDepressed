using DG.Tweening;
using System;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;
using static UnityEngine.LowLevelPhysics2D.PhysicsLayers;

public class CameraWatch : MonoBehaviour
{
    [SerializeField] private Clue _clue;
    [SerializeField] private string _layerName;
    private int layer;
    private Camera _camera;
    private Vector3 _defPosition;
    public static bool CameraFocus = false;


    private void Awake()
    {
        layer = LayerMask.NameToLayer(_layerName);
        _camera = GetComponent<Camera>();
        _defPosition = transform.localPosition;

    }
    public void FocusCameraOnObject(GameObject targetObject, Vector2 targetVector, bool focus)
    {
        CameraFocus = focus;
        if(focus)
        {
            if (targetObject == null) return;

            if (!targetObject.TryGetComponent(out BoxCollider boxCollider))
            {
                Debug.LogWarning($"На объекте {targetObject.name} отсутствует BoxCollider");
                return;
            }

            Vector3 localFaceDir = new Vector3(targetVector.x, 0f, targetVector.y);
            if (localFaceDir.sqrMagnitude < 0.0001f)
                localFaceDir = Vector3.forward;
            localFaceDir.Normalize();
            Vector3 worldFaceDir = targetObject.transform.TransformDirection(localFaceDir).normalized;
            Vector3 lookDirection = -worldFaceDir;
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection, Vector3.up);
            Vector3 targetEuler = targetRotation.eulerAngles;

            Bounds bounds = boxCollider.bounds;
            Vector3 center = bounds.center;
            Vector3 extents = bounds.extents;

            Vector3 targetCamRight = targetRotation * Vector3.right;
            Vector3 targetCamUp = targetRotation * Vector3.up;
            Vector3 targetCamForward = lookDirection;

            float halfWidth =
                Mathf.Abs(targetCamRight.x) * extents.x +
                Mathf.Abs(targetCamRight.y) * extents.y +
                Mathf.Abs(targetCamRight.z) * extents.z;

            float halfHeight =
                Mathf.Abs(targetCamUp.x) * extents.x +
                Mathf.Abs(targetCamUp.y) * extents.y +
                Mathf.Abs(targetCamUp.z) * extents.z;

            float halfDepth =
                Mathf.Abs(targetCamForward.x) * extents.x +
                Mathf.Abs(targetCamForward.y) * extents.y +
                Mathf.Abs(targetCamForward.z) * extents.z;

            float vFovRad = _camera.fieldOfView * Mathf.Deg2Rad;
            float tanHalfV = Mathf.Tan(vFovRad * 0.5f);
            float tanHalfH = tanHalfV * _camera.aspect;

            float distByHeight = halfHeight / tanHalfV;
            float distByWidth = halfWidth / tanHalfH;
            float finalDistance = Mathf.Max(distByHeight, distByWidth) + halfDepth;
            Vector3 targetCamPos = center + worldFaceDir * finalDistance;

            _camera.transform.DOComplete();
            _camera.transform.DOMove(targetCamPos, 1f);
            _camera.transform.DORotate(targetEuler, 1f);

            Debug.Log($"Камера сдвинута на позицию {targetCamPos}, повернута на {targetEuler}");
            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = true;

            if (layer < 0) return;
            _camera.cullingMask &= ~(1 << layer);
        }
        else
        {
            _camera.transform.DOComplete();
            _camera.transform.DOLocalMove(_defPosition, 1f);
            _camera.transform.DOLocalRotate(new Vector3(0, 0, 0), 1f);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            if (layer < 0) return;

            _camera.cullingMask |= (1 << layer);
        }
        
    }

    internal void UnFocus()
    {
        if(CameraFocus)
        {
            _camera.transform.DOComplete();
            _camera.transform.DOLocalMove(_defPosition, 1f);
            _camera.transform.DOLocalRotate(new Vector3(0, 0, 0), 1f);
            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = true;
            if (layer < 0) return;
            _camera.cullingMask |= (1 << layer);
            CameraFocus = false;
        }
    }
}
