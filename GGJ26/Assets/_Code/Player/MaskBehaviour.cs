using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class MaskBehaviour : MonoBehaviour
{
    [SerializeField] private InputActionsHolder _inputAcionsHolder;
    private GameInputActions _gameInputActions;

    [SerializeField] private bool _maskOn;

    [SerializeField] private Light _directionalLight;
    private Color _originalColor;


    private void OnDestroy()
    {
        _gameInputActions.Player.Mask.performed -= ToggleMask;
    }
    void Start()
    {
        Prepare();
        _maskOn = false;

        _originalColor = _directionalLight.color;
    }
    private void Prepare()
    {
        _gameInputActions = _inputAcionsHolder._GameInputActions;
        _gameInputActions.Player.Mask.performed += ToggleMask;
    }
    public void ToggleMask(InputAction.CallbackContext ctx)
    {
        if(_maskOn)
        {
            _maskOn = false;
            _directionalLight.color = _originalColor;
            Debug.Log("Quito mascara");
        }
        else
        {
            _maskOn = true;
            _directionalLight.color = Color.red;
            Debug.Log("Puso mascara");
        }
    }
}
