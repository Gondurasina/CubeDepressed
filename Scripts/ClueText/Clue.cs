using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Clue : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _clueText;
    [SerializeField] private Image _clueSprite;
    [SerializeField] private Transform _puctishka, _camera;
    [SerializeField] private float _maxDistanceToWatch;
    [SerializeField] private LayerMask _PCmask;
    private RaycastHit hit;
    private CameraWatch _cameraWatch;
    public ClueText ClueText { get; private set; }
    private void Start()
    {
        _puctishka.gameObject.SetActive(false);
        _cameraWatch = _camera.GetComponent<CameraWatch>();
    }
    private void Update()
    {
        RayCastPC();
    }

    private void RayCastPC()
    {
        if (Physics.Raycast(_camera.transform.position, _camera.transform.forward, out hit, _maxDistanceToWatch, _PCmask))
        {
            if(hit.transform.gameObject.TryGetComponent<ClueText>(out ClueText newClueText))
            {
               
                newClueText.enabled = true;
                ClueText = newClueText;
                _puctishka.gameObject.SetActive(true);
                _clueText.text = ClueText.GetText();
                _clueSprite.sprite = ClueText.GetSprite();
            }

        }
        else 
        {
            if(ClueText != null)
                ClueText.enabled = false;
            ClueText = null;
            _puctishka.gameObject.SetActive(false);
        }
        
    }
}
