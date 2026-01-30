using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FirstGearGames.SmoothCameraShaker;

public class CameraBehaviour : MonoBehaviour
{
    [Header("Gameplay")]
    [SerializeField] private Transform _targetTransform;
    [SerializeField] private float _lerpSpeed = 10f;
    [SerializeField] private float _targetDistanceZ = 0f;
    [SerializeField] private float _targetDistanceY = 0f;

    [SerializeField] private Vector3 _targetPosition;

    //Camera Shake variables
    [SerializeField] private ShakeData shakeData;
    public CameraShaker Shaker;
    private bool _hasShaken = false;

    // Start is called before the first frame update
    void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        Shaker = GetComponent<CameraShaker>();
    }

    // Update is called once per frame
    void Update()
    {
        GameplayCamera();
        ShakeCamera();
    }
    //La camara sigue el Transform con un Lerp que hace una animacion pequeña para que no sea tan rigido el movimiento
    public void GameplayCamera()
    {
        Vector3 targetPosition = _targetTransform.position + new Vector3(0f, _targetDistanceY, _targetDistanceZ);

        transform.position = Vector3.Lerp(transform.position, targetPosition, _lerpSpeed * Time.deltaTime);
    }
    //La camara tiembla cuando se recolectan todas las llaves, si quieren modificar sus valores, en la carpeta de ScriptableObjects hay un Scriptable con sus atributos
    public void ShakeCamera()
    {
        if(WinCondition.AllKeysCollected && !_hasShaken)
        {
            CameraShakerHandler.Shake(shakeData);
            _hasShaken = true;
        }
    }
}
