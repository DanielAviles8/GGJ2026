using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnEnterDangerZoneDo : MonoBehaviour
{
    [SerializeField] private GameObject gameOverCanvas;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameOverScreen();
        }
    }

    private void GameOverScreen()
    {
        gameOverCanvas.SetActive(true);
    }
}
