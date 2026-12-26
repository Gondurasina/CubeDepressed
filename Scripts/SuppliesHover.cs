using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.GraphicsBuffer;

public class SuppliesHover : MonoBehaviour, IActiveFocus
{
    [SerializeField] private GameObject _myinfo;
    [SerializeField] private SuppliesStats _myStats;
    [SerializeField] private float _rotationYPerSecond, _startRotationZ, _startPositionY;
    [SerializeField] private Material _hovverMaterial;
    [SerializeField] private MeshRenderer _meshRender;
    private Vector3 _startPos, _startRot;


    private void Awake()
    {
        _startPos = transform.position;
        _startRot = transform.eulerAngles;

    }
    private void Update()
    {
        if(!CameraWatch.CameraFocus)
            this.enabled = false;
        float deltaTime = Time.deltaTime;
        transform.eulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y + +_rotationYPerSecond * deltaTime, _startRotationZ);
    }

    private void OnEnable()
    {
        _myinfo.SetActive(true);
        _myStats.SetStats();
        transform.rotation = Quaternion.Euler(transform.rotation.x, transform.rotation.y, _startRotationZ);
        transform.position = new Vector3(transform.position.x, transform.position.y + _startPositionY, transform.position.z);
        List<Material> list = new List<Material>(_meshRender.sharedMaterials);
        list.Add(_hovverMaterial);
        _meshRender.sharedMaterials = list.ToArray();
    }
    private void OnDisable()
    {
        _myinfo.SetActive(false);
        transform.eulerAngles = _startRot;
        transform.position = _startPos;

        List<Material> list = new List<Material>(_meshRender.sharedMaterials);
        list.RemoveAt(list.Count - 1);
        _meshRender.sharedMaterials = list.ToArray();
    }
    public (int stamina, int price) GetSuppliesStats()
    {
        return (_myStats.GetStamina(), _myStats.GetCount());
    }
    public SuppliesStats GetStats()
    {
        return _myStats;
    }
}
