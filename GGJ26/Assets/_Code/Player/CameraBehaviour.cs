using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using FirstGearGames.SmoothCameraShaker;

public class CameraBehaviour : MonoBehaviour
{
    [Header("Gameplay")]
    [SerializeField] private Transform _targetTransform;
    [SerializeField] private float _lerpSpeed = 10f;
    [SerializeField] private float _targetDistanceZ = 0f;
    [SerializeField] private float _targetDistanceY = 0f;

    [SerializeField] private Vector3 _targetPosition;

    //[SerializeField] private ShakeData shakeData;
    //public CameraShaker Shaker;
    // Start is called before the first frame update
    void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        //Shaker = GetComponent<CameraShaker>();
    }

    // Update is called once per frame
    void Update()
    {
        GameplayCamera(); 
    }
    public void GameplayCamera()
    {
        Vector3 targetPosition = _targetTransform.position + new Vector3(0f, _targetDistanceY, _targetDistanceZ);

        transform.position = Vector3.Lerp(transform.position, targetPosition, _lerpSpeed * Time.deltaTime);
    } 
}
