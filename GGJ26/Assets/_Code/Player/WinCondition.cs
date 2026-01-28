using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WinCondition : MonoBehaviour
{
    public static int KeysCollected;
    public static bool AllKeysCollected;

    [SerializeField] private Light _directionalLight;
    private Color _originalColor;
    private float _originalIntensity;
    [SerializeField] private float _intensitySpeed = 3f;


    // Start is called before the first frame update
    void Start()
    {
        KeysCollected = 0;
        AllKeysCollected = false;
    }

    // Update is called once per frame
    void Update()
    {
        EndSequence();
    }
    void EndSequence()
    {
        if(KeysCollected == 2)
        {
            AllKeysCollected = true;
            _directionalLight.color = Color.red;

            if (_directionalLight.intensity < 50f)
            {
                _directionalLight.intensity += _intensitySpeed * Time.deltaTime;
                _directionalLight.intensity = Mathf.Clamp(_directionalLight.intensity, 0f, 50f);
            }
        }
    }
}
