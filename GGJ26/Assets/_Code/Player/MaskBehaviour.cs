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

        //Setea la iluminacion standard aal inicio
        _originalColor = _directionalLight.color;
        _originalIntensity = _directionalLight.intensity;

        _allSpawnPathParticles = FindObjectsOfType<SpawnPathParticles>();
    }
    private void Prepare()
    {
        _gameInputActions = _inputAcionsHolder._GameInputActions;
        _gameInputActions.Player.Mask.performed += ToggleMask;
    }
    //Cuando el Player presiona Q activa el toggle de ponerse/quitarse la mascara
    public void ToggleMask(InputAction.CallbackContext ctx)
    {
        if (WinCondition.AllKeysCollected) return;
        if(_maskOn)
        {
            //Aqui se la quita
            _maskOn = false;
            //Aqui vuelve la iluminacion a la normalidad
            _directionalLight.color = _originalColor;
            _directionalLight.intensity = _originalIntensity;

            //Aqui limpia las particulas
            foreach (var spp in _allSpawnPathParticles)
            {
                if (spp != null)
                    spp.ClearParticles();
            }
        }
        else
        {
            //Aqui se la pone
            _maskOn = true;
            //Aqui cambia la iluminacion
            _directionalLight.color = Color.red;
            _directionalLight.intensity = 10;
            //Aqui pone las particulas (Ojo, las particulas las crean las llaves, no el Player)
            foreach (var spp in _allSpawnPathParticles)
            {
                if (spp != null)
                    spp.DrawPath();
            }
        }
    }
    
}
