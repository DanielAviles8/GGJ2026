using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.AI;

public class MaskBehaviour : MonoBehaviour
{
    [SerializeField] private InputActionsHolder _inputAcionsHolder;
    private GameInputActions _gameInputActions;

    [SerializeField] public static bool _maskOn;

    //Efectos de luces
    [SerializeField] private Light _directionalLight;
    private Color _originalColor;
    private float _originalIntensity;

    //Instancia de la clase de las particulas
    private SpawnPathParticles[] _allSpawnPathParticles;

    private void OnDestroy()
    {
        _gameInputActions.Player.Mask.performed -= ToggleMask;
    }
    void Start()
    {
        Prepare();
        _maskOn = false;

        _originalColor = _directionalLight.color;
        _originalIntensity = _directionalLight.intensity;

        _allSpawnPathParticles = FindObjectsOfType<SpawnPathParticles>();
    }
    private void Prepare()
    {
        _gameInputActions = _inputAcionsHolder._GameInputActions;
        _gameInputActions.Player.Mask.performed += ToggleMask;
    }
    public void ToggleMask(InputAction.CallbackContext ctx)
    {
        if (WinCondition.AllKeysCollected) return;
        if(_maskOn)
        {
            _maskOn = false;
            _directionalLight.color = _originalColor;
            _directionalLight.intensity = _originalIntensity;

            foreach (var spp in _allSpawnPathParticles)
            {
                if (spp != null)
                    spp.ClearParticles();
            }
        }
        else
        {
            _maskOn = true;
            _directionalLight.color = Color.red;
            _directionalLight.intensity = 10;

            foreach (var spp in _allSpawnPathParticles)
            {
                if (spp != null)
                    spp.DrawPath();
            }
        }
    }
    
}
