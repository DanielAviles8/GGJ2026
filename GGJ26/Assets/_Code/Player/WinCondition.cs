using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WinCondition : MonoBehaviour
{
    //Mucho cuidado con estas variables porque estan siendo modificadas en otros scripts
    public static int KeysCollected;
    public static bool AllKeysCollected;
    
    //Numero de llaves necesarias para ganar
    private int KeysNeededToWin = 2;

    [SerializeField] private Light _directionalLight;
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
        //Esto se puede quitar de aqui para no gastar tantos recursos checando esto cada frame, pero se me olvido hacerlo xd
        EndSequence();
    }
    //La secuencia final que inicia cuando se recogen todas las llaves para ganar, se desactiva lo de ponerse y quitarse la mascara, la luz cambia permanentemente y la camara tiembla
    void EndSequence()
    {
        if(KeysCollected == KeysNeededToWin)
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

    public int getKeysToWin()
    {
        return KeysCollected;
    }

    public int getNeededKeysToWin()
    {
        return KeysNeededToWin;
    }

}
